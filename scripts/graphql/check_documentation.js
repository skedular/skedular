#!/usr/bin/env node
'use strict';

const fs = require('node:fs');
const path = require('node:path');
const graphql = require('../../src/web/node_modules/.pnpm/graphql@17.1.0/node_modules/graphql');
const {parse, visit} = graphql;

const exclusionsPath = path.join(__dirname, 'documentation_exclusions.json');
const exclusionEntries = JSON.parse(fs.readFileSync(exclusionsPath, 'utf8'));
const exclusions = new Set(exclusionEntries.map(x => x.coordinate));
const args = process.argv.slice(2);
if (!args.length) {
    console.error('Usage: node scripts/graphql/check_documentation.js <schema.graphqls> [...]');
    process.exit(2);
}
let findings = 0;
for (const filename of args) {
    const source = fs.readFileSync(filename, 'utf8');
    const ast = parse(source, {noLocation: false});
    const domain = filename.match(/src\/([^/]+)\/(?:apis|domain)\//)?.[1] ?? 'gateway';
    const missing = (node, coordinate, kind) => {
        if (!node.description && !exclusions.has(coordinate)) {
            const line = node.loc?.startToken?.line ?? '?';
            console.error(`${filename}:${line}: ${domain} ${kind} ${coordinate} has no description`);
            findings++;
        }
    };
    for (const definition of ast.definitions) {
        if (definition.fields) {
            for (const field of definition.fields) {
                const coordinate = `${definition.name?.value ?? 'schema'}.${field.name.value}`;
                let kind = 'field';
                if (definition.kind === 'InputObjectTypeDefinition') kind = 'input field';
                else if (definition.kind === 'InterfaceTypeDefinition') kind = 'interface field';
                else if (definition.name?.value === 'Query') kind = 'query';
                else if (definition.name?.value === 'Mutation') kind = 'mutation';
                else if (definition.name?.value === 'Subscription') kind = 'subscription';
                missing(field, coordinate, kind);
                for (const argument of field.arguments ?? []) missing(argument, `${coordinate}(${argument.name.value})`, 'argument');
            }
        }
        if (definition.values) for (const value of definition.values) missing(value, `${definition.name.value}.${value.name.value}`, 'enum value');
        if (definition.kind === 'DirectiveDefinition') {
            missing(definition, `@${definition.name.value}`, 'directive');
            for (const argument of definition.arguments ?? []) missing(argument, `@${definition.name.value}(${argument.name.value})`, 'directive argument');
        }
    }
    visit(ast, {
        ObjectTypeDefinition(n) {
            missing(n, n.name.value, 'type');
        },
        InterfaceTypeDefinition(n) {
            missing(n, n.name.value, 'interface');
        },
        InputObjectTypeDefinition(n) {
            missing(n, n.name.value, 'input');
        },
        EnumTypeDefinition(n) {
            missing(n, n.name.value, 'enum');
        },
        ScalarTypeDefinition(n) {
            missing(n, n.name.value, 'scalar');
        },
        UnionTypeDefinition(n) {
            missing(n, n.name.value, 'union');
        },
    });
}
if (findings) {
    console.error(`GraphQL documentation coverage failed: ${findings} missing descriptions.`);
    process.exit(1);
}
console.log(`GraphQL documentation coverage passed for ${args.length} schema file(s).`);
