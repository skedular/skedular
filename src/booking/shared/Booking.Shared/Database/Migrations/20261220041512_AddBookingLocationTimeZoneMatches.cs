using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Booking.Shared.Database.Migrations;

/// <inheritdoc />
public partial class _20261220041512_AddBookingLocationTimeZoneMatches : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<string>(
            name: "IdentityId",
            table: "ApiKeyCredential",
            type: "character varying(200)",
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(100)",
            oldMaxLength: 100);

        migrationBuilder.Sql("""
            CREATE FUNCTION booking_location_time_zone_matches(
                zone_id text, starts_at timestamptz, ends_at timestamptz,
                now_utc timestamptz, upcoming boolean)
            RETURNS boolean
            LANGUAGE plpgsql STABLE
            AS $function$
            DECLARE
                local_now timestamp;
                wall_time timestamp;
                candidate timestamptz;
                probe timestamptz;
                candidate_offset interval;
                probe_offset interval;
            BEGIN
                IF zone_id IS NULL OR zone_id = '' THEN
                    RETURN false;
                END IF;

                BEGIN
                    local_now := now_utc AT TIME ZONE zone_id;
                EXCEPTION WHEN invalid_parameter_value THEN
                    RETURN false;
                END;
                FOREACH wall_time IN ARRAY ARRAY[
                    local_now, starts_at AT TIME ZONE 'UTC', ends_at AT TIME ZONE 'UTC'
                ] LOOP
                    candidate := wall_time AT TIME ZONE zone_id;
                    IF candidate AT TIME ZONE zone_id <> wall_time THEN
                        RETURN false;
                    END IF;

                    candidate_offset := (candidate AT TIME ZONE zone_id) - (candidate AT TIME ZONE 'UTC');
                    FOREACH probe IN ARRAY ARRAY[candidate - interval '1 day', candidate + interval '1 day'] LOOP
                        probe_offset := (probe AT TIME ZONE zone_id) - (probe AT TIME ZONE 'UTC');
                        IF probe_offset <> candidate_offset AND
                           (candidate + (candidate_offset - probe_offset)) AT TIME ZONE zone_id = wall_time THEN
                            RETURN false;
                        END IF;
                    END LOOP;
                END LOOP;

                RETURN NOT upcoming OR (ends_at AT TIME ZONE 'UTC') > local_now;
            END
            $function$;
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DROP FUNCTION booking_location_time_zone_matches(text, timestamptz, timestamptz, timestamptz, boolean);");
        migrationBuilder.AlterColumn<string>(
            name: "IdentityId",
            table: "ApiKeyCredential",
            type: "character varying(100)",
            maxLength: 100,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(200)");
    }
}
