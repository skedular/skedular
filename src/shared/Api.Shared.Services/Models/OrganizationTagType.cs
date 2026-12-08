using HotChocolate;

namespace Api.Shared.Services.Models;

[GraphQLDescription("Categories used to label organizations, locations, resources, and amenities.")]
public enum OrganizationTagType
{
    [GraphQLDescription("A custom organization-defined tag.")]
    Custom,

    [GraphQLDescription("Organization tag category for Zone.")]
    Zone,

    [GraphQLDescription("Organization tag category for Product.")]
    Product,

    [GraphQLDescription("Organization tag category for Desk.")]
    ResourceDesk,

    [GraphQLDescription("Organization tag category for Room.")]
    ResourceRoom,

    [GraphQLDescription("Organization tag category for Parking.")]
    ResourceParking,

    [GraphQLDescription("Organization tag category for Others.")]
    ResourceOthers,

    [GraphQLDescription("Organization tag category for Entire Location.")]
    ResourceEntireLocation,

    [GraphQLDescription("Organization tag category for Car Park Space.")]
    LocationSpaceTypeCarParkSpace,

    [GraphQLDescription("Organization tag category for Event Space.")]
    LocationSpaceTypeEventSpace,

    [GraphQLDescription("Organization tag category for Meeting Space.")]
    LocationSpaceTypeMeetingSpace,

    [GraphQLDescription("Organization tag category for Office Space.")]
    LocationSpaceTypeOfficeSpace,

    [GraphQLDescription("Organization tag category for Retail Space.")]
    LocationSpaceTypeRetailSpace,

    [GraphQLDescription("Organization tag category for Storage Space.")]
    LocationSpaceTypeStorageSpace,

    [GraphQLDescription("Organization tag category for Studio Space.")]
    LocationSpaceTypeStudioSpace,

    [GraphQLDescription("Organization tag category for Commercial Kitchen.")]
    LocationSpaceTypeCommercialKitchen,

    [GraphQLDescription("Organization tag category for Shoot Location.")]
    LocationSpaceTypeShootLocation,

    [GraphQLDescription("Organization tag category for Others.")]
    LocationSpaceTypeOthers,

    [GraphQLDescription("Organization tag category for High Speed WiFi.")]
    AmenityHighSpeedWifi,

    [GraphQLDescription("Organization tag category for Dedicated VLAN.")]
    AmenityDedicatedVlan,

    [GraphQLDescription("Organization tag category for Wired Ethernet.")]
    AmenityWiredEthernet,

    [GraphQLDescription("Organization tag category for Guest Network.")]
    AmenityGuestNetwork,

    [GraphQLDescription("Organization tag category for VPN Support.")]
    AmenityVpnSupport,

    [GraphQLDescription("Organization tag category for Backup Internet.")]
    AmenityBackupInternet,

    [GraphQLDescription("Organization tag category for Network Printing.")]
    AmenityNetworkPrinting,

    [GraphQLDescription("Organization tag category for Secure SSID.")]
    AmenitySecureSsid,

    [GraphQLDescription("Organization tag category for Public IP Option.")]
    AmenityPublicIpOption,

    [GraphQLDescription("Organization tag category for Standard Power Outlets.")]
    AmenityStandardPowerOutlets,

    [GraphQLDescription("Organization tag category for USB-A Ports.")]
    AmenityUsbAPorts,

    [GraphQLDescription("Organization tag category for USB-C Ports.")]
    AmenityUsbCPorts,

    [GraphQLDescription("Organization tag category for Wireless Charging.")]
    AmenityWirelessCharging,

    [GraphQLDescription("Organization tag category for Power Strips.")]
    AmenityPowerStrips,

    [GraphQLDescription("Organization tag category for UPS Backed Power.")]
    AmenityUpsBackedPower,

    [GraphQLDescription("Organization tag category for Monitor Docking Station.")]
    AmenityMonitorDockingStation,

    [GraphQLDescription("Organization tag category for Laptop Stand Availability.")]
    AmenityLaptopStandAvailability,

    [GraphQLDescription("Organization tag category for Adjustable Desk.")]
    AmenityAdjustableDesk,

    [GraphQLDescription("Organization tag category for Standing Desk.")]
    AmenityStandingDesk,

    [GraphQLDescription("Organization tag category for Fixed Desk.")]
    AmenityFixedDesk,

    [GraphQLDescription("Organization tag category for Ergonomic Chair.")]
    AmenityErgonomicChair,

    [GraphQLDescription("Organization tag category for Executive Chair.")]
    AmenityExecutiveChair,

    [GraphQLDescription("Organization tag category for Dual Monitor Setup.")]
    AmenityDualMonitorSetup,

    [GraphQLDescription("Organization tag category for Privacy Desk Divider.")]
    AmenityPrivacyDeskDivider,

    [GraphQLDescription("Organization tag category for Lockable Pedestal.")]
    AmenityLockablePedestal,

    [GraphQLDescription("Organization tag category for Whiteboard at Desk.")]
    AmenityWhiteboardAtDesk,

    [GraphQLDescription("Organization tag category for Task Lamp.")]
    AmenityTaskLamp,

    [GraphQLDescription("Organization tag category for Whiteboard.")]
    AmenityWhiteboard,

    [GraphQLDescription("Organization tag category for Glass Board.")]
    AmenityGlassBoard,

    [GraphQLDescription("Organization tag category for Flip Chart.")]
    AmenityFlipChart,

    [GraphQLDescription("Organization tag category for Markers Included.")]
    AmenityMarkersIncluded,

    [GraphQLDescription("Organization tag category for Projector.")]
    AmenityProjector,

    [GraphQLDescription("Organization tag category for Large Display.")]
    AmenityLargeDisplay,

    [GraphQLDescription("Organization tag category for HDMI USB-C Casting.")]
    AmenityHdmiUsbCCasting,

    [GraphQLDescription("Organization tag category for Video Conferencing Kit.")]
    AmenityVideoConferencingKit,

    [GraphQLDescription("Organization tag category for Speakerphone.")]
    AmenitySpeakerphone,

    [GraphQLDescription("Organization tag category for Room Camera.")]
    AmenityRoomCamera,

    [GraphQLDescription("Organization tag category for Conference Table.")]
    AmenityConferenceTable,

    [GraphQLDescription("Organization tag category for Breakout Area.")]
    AmenityBreakoutArea,

    [GraphQLDescription("Organization tag category for Acoustic Treatment.")]
    AmenityAcousticTreatment,

    [GraphQLDescription("Organization tag category for Soundproof Room.")]
    AmenitySoundproofRoom,

    [GraphQLDescription("Organization tag category for Phone Booth.")]
    AmenityPhoneBooth,

    [GraphQLDescription("Organization tag category for Quiet Zone.")]
    AmenityQuietZone,

    [GraphQLDescription("Organization tag category for Focus Room.")]
    AmenityFocusRoom,

    [GraphQLDescription("Organization tag category for Confidential Meeting Room.")]
    AmenityConfidentialMeetingRoom,

    [GraphQLDescription("Organization tag category for Noise Cancelling Panels.")]
    AmenityNoiseCancellingPanels,

    [GraphQLDescription("Organization tag category for Air Conditioning.")]
    AmenityAirConditioning,

    [GraphQLDescription("Organization tag category for Heating.")]
    AmenityHeating,

    [GraphQLDescription("Organization tag category for Fresh Air Ventilation.")]
    AmenityFreshAirVentilation,

    [GraphQLDescription("Organization tag category for Operable Windows.")]
    AmenityOperableWindows,

    [GraphQLDescription("Organization tag category for Natural Light.")]
    AmenityNaturalLight,

    [GraphQLDescription("Organization tag category for Blackout Blinds.")]
    AmenityBlackoutBlinds,

    [GraphQLDescription("Organization tag category for Ambient Lighting Controls.")]
    AmenityAmbientLightingControls,

    [GraphQLDescription("Organization tag category for Temperature Controls.")]
    AmenityTemperatureControls,

    [GraphQLDescription("Organization tag category for Air Purifier.")]
    AmenityAirPurifier,

    [GraphQLDescription("Organization tag category for Humidity Control.")]
    AmenityHumidityControl,

    [GraphQLDescription("Organization tag category for Coffee Machine.")]
    AmenityCoffeeMachine,

    [GraphQLDescription("Organization tag category for Tea Station.")]
    AmenityTeaStation,

    [GraphQLDescription("Organization tag category for Filtered Water.")]
    AmenityFilteredWater,

    [GraphQLDescription("Organization tag category for Sparkling Water.")]
    AmenitySparklingWater,

    [GraphQLDescription("Organization tag category for Snack Bar.")]
    AmenitySnackBar,

    [GraphQLDescription("Organization tag category for Kitchenette.")]
    AmenityKitchenette,

    [GraphQLDescription("Organization tag category for Full Kitchen.")]
    AmenityFullKitchen,

    [GraphQLDescription("Organization tag category for Refrigerator.")]
    AmenityRefrigerator,

    [GraphQLDescription("Organization tag category for Microwave.")]
    AmenityMicrowave,

    [GraphQLDescription("Organization tag category for Dishwasher.")]
    AmenityDishwasher,

    [GraphQLDescription("Organization tag category for Catering Support.")]
    AmenityCateringSupport,

    [GraphQLDescription("Organization tag category for Wheelchair Accessible Entrance.")]
    AmenityWheelchairAccessibleEntrance,

    [GraphQLDescription("Organization tag category for Elevator Access.")]
    AmenityElevatorAccess,

    [GraphQLDescription("Organization tag category for Accessible Restroom.")]
    AmenityAccessibleRestroom,

    [GraphQLDescription("Organization tag category for Accessible Desk Height.")]
    AmenityAccessibleDeskHeight,

    [GraphQLDescription("Organization tag category for Braille Signage.")]
    AmenityBrailleSignage,

    [GraphQLDescription("Organization tag category for Hearing Loop.")]
    AmenityHearingLoop,

    [GraphQLDescription("Organization tag category for Step Free Path.")]
    AmenityStepFreePath,

    [GraphQLDescription("Organization tag category for Wide Doorways.")]
    AmenityWideDoorways,

    [GraphQLDescription("Organization tag category for Gender Neutral Restroom.")]
    AmenityGenderNeutralRestroom,

    [GraphQLDescription("Organization tag category for Prayer Room.")]
    AmenityPrayerRoom,

    [GraphQLDescription("Organization tag category for 24/7 Access.")]
    AmenityAccess247,

    [GraphQLDescription("Organization tag category for Business Hours Access.")]
    AmenityBusinessHoursAccess,

    [GraphQLDescription("Organization tag category for Keycard Entry.")]
    AmenityKeycardEntry,

    [GraphQLDescription("Organization tag category for Biometric Entry.")]
    AmenityBiometricEntry,

    [GraphQLDescription("Organization tag category for Reception Desk.")]
    AmenityReceptionDesk,

    [GraphQLDescription("Organization tag category for Visitor Management.")]
    AmenityVisitorManagement,

    [GraphQLDescription("Organization tag category for CCTV.")]
    AmenityCctv,

    [GraphQLDescription("Organization tag category for On Site Security.")]
    AmenityOnSiteSecurity,

    [GraphQLDescription("Organization tag category for Lockable Room.")]
    AmenityLockableRoom,

    [GraphQLDescription("Organization tag category for Locker Storage.")]
    AmenityLockerStorage,

    [GraphQLDescription("Organization tag category for Alarm System.")]
    AmenityAlarmSystem,

    [GraphQLDescription("Organization tag category for Restrooms Nearby.")]
    AmenityRestroomsNearby,

    [GraphQLDescription("Organization tag category for Shower Facilities.")]
    AmenityShowerFacilities,

    [GraphQLDescription("Organization tag category for End of Trip Facilities.")]
    AmenityEndOfTripFacilities,

    [GraphQLDescription("Organization tag category for Bike Storage.")]
    AmenityBikeStorage,

    [GraphQLDescription("Organization tag category for Loading Dock Access.")]
    AmenityLoadingDockAccess,

    [GraphQLDescription("Organization tag category for Freight Elevator.")]
    AmenityFreightElevator,

    [GraphQLDescription("Organization tag category for Mail Handling.")]
    AmenityMailHandling,

    [GraphQLDescription("Organization tag category for Package Receiving.")]
    AmenityPackageReceiving,

    [GraphQLDescription("Organization tag category for Storage Room.")]
    AmenityStorageRoom,

    [GraphQLDescription("Organization tag category for Waste Recycling Station.")]
    AmenityWasteRecyclingStation,

    [GraphQLDescription("Organization tag category for On Site Parking.")]
    AmenityOnSiteParking,

    [GraphQLDescription("Organization tag category for Reserved Parking.")]
    AmenityReservedParking,

    [GraphQLDescription("Organization tag category for EV Charging.")]
    AmenityEvCharging,

    [GraphQLDescription("Organization tag category for Street Parking Nearby.")]
    AmenityStreetParkingNearby,

    [GraphQLDescription("Organization tag category for Public Transit Nearby.")]
    AmenityPublicTransitNearby,

    [GraphQLDescription("Organization tag category for Taxi Rideshare Zone.")]
    AmenityTaxiRideshareZone,

    [GraphQLDescription("Organization tag category for Bicycle Friendly Access.")]
    AmenityBicycleFriendlyAccess,

    [GraphQLDescription("Organization tag category for Gym Access.")]
    AmenityGymAccess,

    [GraphQLDescription("Organization tag category for Wellness Room.")]
    AmenityWellnessRoom,

    [GraphQLDescription("Organization tag category for Nap Pod Room.")]
    AmenityNapPodRoom,

    [GraphQLDescription("Organization tag category for Outdoor Terrace.")]
    AmenityOutdoorTerrace,

    [GraphQLDescription("Organization tag category for Garden Patio.")]
    AmenityGardenPatio,

    [GraphQLDescription("Organization tag category for Game Lounge Area.")]
    AmenityGameLoungeArea,

    [GraphQLDescription("Organization tag category for Standing Meeting Zone.")]
    AmenityStandingMeetingZone,

    [GraphQLDescription("Organization tag category for Meditation Room.")]
    AmenityMeditationRoom,

    [GraphQLDescription("Organization tag category for Childcare Nearby.")]
    AmenityChildcareNearby,

    [GraphQLDescription("Organization tag category for Family Room.")]
    AmenityFamilyRoom,

    [GraphQLDescription("Organization tag category for Lactation Room.")]
    AmenityLactationRoom,

    [GraphQLDescription("Organization tag category for Pet Friendly.")]
    AmenityPetFriendly,

    [GraphQLDescription("Organization tag category for Service Animal Ready.")]
    AmenityServiceAnimalReady,

    [GraphQLDescription("Organization tag category for IT Support On Site.")]
    AmenityItSupportOnSite,

    [GraphQLDescription("Organization tag category for Front Desk Support.")]
    AmenityFrontDeskSupport,

    [GraphQLDescription("Organization tag category for Community Manager.")]
    AmenityCommunityManager,

    [GraphQLDescription("Organization tag category for Cleaning Service.")]
    AmenityCleaningService,

    [GraphQLDescription("Organization tag category for After Hours Support.")]
    AmenityAfterHoursSupport,

    [GraphQLDescription("Organization tag category for Facilities Helpdesk.")]
    AmenityFacilitiesHelpdesk,

    [GraphQLDescription("Organization tag category for On Demand Setup.")]
    AmenityOnDemandSetup,

    [GraphQLDescription("Organization tag category for Hourly Bookable.")]
    AmenityHourlyBookable,

    [GraphQLDescription("Organization tag category for Daily Pass.")]
    AmenityDailyPass,

    [GraphQLDescription("Organization tag category for Monthly Membership.")]
    AmenityMonthlyMembership,

    [GraphQLDescription("Organization tag category for Minimum Booking Duration.")]
    AmenityMinimumBookingDuration,

    [GraphQLDescription("Organization tag category for Max Capacity.")]
    AmenityMaxCapacity,

    [GraphQLDescription("Organization tag category for Cancellation Flexibility.")]
    AmenityCancellationFlexibility,

    [GraphQLDescription("Organization tag category for Refundable Booking.")]
    AmenityRefundableBooking,

    [GraphQLDescription("Organization tag category for Deposit Required.")]
    AmenityDepositRequired,

    [GraphQLDescription("Organization tag category for Lead Time Requirement.")]
    AmenityLeadTimeRequirement,

    [GraphQLDescription("Organization tag category for Check In Required.")]
    AmenityCheckInRequired,

    [GraphQLDescription("Organization tag category for Host Approval Required.")]
    AmenityHostApprovalRequired,

    [GraphQLDescription("Organization tag category for Desk Phone.")]
    AmenityDeskPhone,

    [GraphQLDescription("Organization tag category for Keyboard Mouse Included.")]
    AmenityKeyboardMouseIncluded,

    [GraphQLDescription("Organization tag category for Monitor Arm.")]
    AmenityMonitorArm,

    [GraphQLDescription("Organization tag category for Boardroom Layout.")]
    AmenityBoardroomLayout,

    [GraphQLDescription("Organization tag category for Classroom Layout.")]
    AmenityClassroomLayout,

    [GraphQLDescription("Organization tag category for Hybrid Ready.")]
    AmenityHybridReady,

    [GraphQLDescription("Organization tag category for Recording Enabled.")]
    AmenityRecordingEnabled,

    [GraphQLDescription("Organization tag category for Stage.")]
    AmenityStage,

    [GraphQLDescription("Organization tag category for PA System.")]
    AmenityPaSystem,

    [GraphQLDescription("Organization tag category for Lighting Rig.")]
    AmenityLightingRig,

    [GraphQLDescription("Organization tag category for Movable Seating.")]
    AmenityMovableSeating,

    [GraphQLDescription("Organization tag category for Event Staff Support.")]
    AmenityEventStaffSupport,

    [GraphQLDescription("Organization tag category for Sound Booth.")]
    AmenitySoundBooth,

    [GraphQLDescription("Organization tag category for Green Screen.")]
    AmenityGreenScreen,

    [GraphQLDescription("Organization tag category for Specialized Tools Equipment.")]
    AmenitySpecializedToolsEquipment,

    [GraphQLDescription("Organization tag category for Safety Compliance Kit.")]
    AmenitySafetyComplianceKit,
}

public static class OrganizationTagTypeConstants
{
    public const string Custom = "CUSTOM";
    public const string Zone = "ZONE";
    public const string Product = "PRODUCT";

    public const string ResourceDesk = "RESOURCE_DESK";
    public const string ResourceRoom = "RESOURCE_ROOM";
    public const string ResourceParking = "RESOURCE_PARKING";
    public const string ResourceOthers = "RESOURCE_OTHERS";
    public const string ResourceEntireLocation = "RESOURCE_ENTIRE_LOCATION";

    public const string LocationSpaceTypeCarParkSpace = "LOCATION_SPACE_TYPE_CARPARK_SPACE";
    public const string LocationSpaceTypeEventSpace = "LOCATION_SPACE_TYPE_EVENT_SPACE";
    public const string LocationSpaceTypeMeetingSpace = "LOCATION_SPACE_TYPE_MEETING_SPACE";
    public const string LocationSpaceTypeOfficeSpace = "LOCATION_SPACE_TYPE_OFFICE_SPACE";
    public const string LocationSpaceTypeRetailSpace = "LOCATION_SPACE_TYPE_RETAIL_SPACE";
    public const string LocationSpaceTypeStorageSpace = "LOCATION_SPACE_TYPE_STORAGE_SPACE";
    public const string LocationSpaceTypeStudioSpace = "LOCATION_SPACE_TYPE_STUDIO_SPACE";
    public const string LocationSpaceTypeCommercialKitchen = "LOCATION_SPACE_TYPE_COMMERCIAL_KITCHEN";
    public const string LocationSpaceTypeShootLocation = "LOCATION_SPACE_TYPE_SHOOT_LOCATION";
    public const string LocationSpaceTypeOthers = "LOCATION_SPACE_TYPE_OTHERS";

    public const string AmenityHighSpeedWifi = "AMENITY_HIGH_SPEED_WIFI";
    public const string AmenityDedicatedVlan = "AMENITY_DEDICATED_VLAN";
    public const string AmenityWiredEthernet = "AMENITY_WIRED_ETHERNET";
    public const string AmenityGuestNetwork = "AMENITY_GUEST_NETWORK";
    public const string AmenityVpnSupport = "AMENITY_VPN_SUPPORT";
    public const string AmenityBackupInternet = "AMENITY_BACKUP_INTERNET";
    public const string AmenityNetworkPrinting = "AMENITY_NETWORK_PRINTING";
    public const string AmenitySecureSsid = "AMENITY_SECURE_SSID";
    public const string AmenityPublicIpOption = "AMENITY_PUBLIC_IP_OPTION";
    public const string AmenityStandardPowerOutlets = "AMENITY_STANDARD_POWER_OUTLETS";
    public const string AmenityUsbAPorts = "AMENITY_USB_A_PORTS";
    public const string AmenityUsbCPorts = "AMENITY_USB_C_PORTS";
    public const string AmenityWirelessCharging = "AMENITY_WIRELESS_CHARGING";
    public const string AmenityPowerStrips = "AMENITY_POWER_STRIPS";
    public const string AmenityUpsBackedPower = "AMENITY_UPS_BACKED_POWER";
    public const string AmenityMonitorDockingStation = "AMENITY_MONITOR_DOCKING_STATION";
    public const string AmenityLaptopStandAvailability = "AMENITY_LAPTOP_STAND_AVAILABILITY";
    public const string AmenityAdjustableDesk = "AMENITY_ADJUSTABLE_DESK";
    public const string AmenityStandingDesk = "AMENITY_STANDING_DESK";
    public const string AmenityFixedDesk = "AMENITY_FIXED_DESK";
    public const string AmenityErgonomicChair = "AMENITY_ERGONOMIC_CHAIR";
    public const string AmenityExecutiveChair = "AMENITY_EXECUTIVE_CHAIR";
    public const string AmenityDualMonitorSetup = "AMENITY_DUAL_MONITOR_SETUP";
    public const string AmenityPrivacyDeskDivider = "AMENITY_PRIVACY_DESK_DIVIDER";
    public const string AmenityLockablePedestal = "AMENITY_LOCKABLE_PEDESTAL";
    public const string AmenityWhiteboardAtDesk = "AMENITY_WHITEBOARD_AT_DESK";
    public const string AmenityTaskLamp = "AMENITY_TASK_LAMP";
    public const string AmenityWhiteboard = "AMENITY_WHITEBOARD";
    public const string AmenityGlassBoard = "AMENITY_GLASS_BOARD";
    public const string AmenityFlipChart = "AMENITY_FLIP_CHART";
    public const string AmenityMarkersIncluded = "AMENITY_MARKERS_INCLUDED";
    public const string AmenityProjector = "AMENITY_PROJECTOR";
    public const string AmenityLargeDisplay = "AMENITY_LARGE_DISPLAY";
    public const string AmenityHdmiUsbCCasting = "AMENITY_HDMI_USB_C_CASTING";
    public const string AmenityVideoConferencingKit = "AMENITY_VIDEO_CONFERENCING_KIT";
    public const string AmenitySpeakerphone = "AMENITY_SPEAKERPHONE";
    public const string AmenityRoomCamera = "AMENITY_ROOM_CAMERA";
    public const string AmenityConferenceTable = "AMENITY_CONFERENCE_TABLE";
    public const string AmenityBreakoutArea = "AMENITY_BREAKOUT_AREA";
    public const string AmenityAcousticTreatment = "AMENITY_ACOUSTIC_TREATMENT";
    public const string AmenitySoundproofRoom = "AMENITY_SOUNDPROOF_ROOM";
    public const string AmenityPhoneBooth = "AMENITY_PHONE_BOOTH";
    public const string AmenityQuietZone = "AMENITY_QUIET_ZONE";
    public const string AmenityFocusRoom = "AMENITY_FOCUS_ROOM";
    public const string AmenityConfidentialMeetingRoom = "AMENITY_CONFIDENTIAL_MEETING_ROOM";
    public const string AmenityNoiseCancellingPanels = "AMENITY_NOISE_CANCELLING_PANELS";
    public const string AmenityAirConditioning = "AMENITY_AIR_CONDITIONING";
    public const string AmenityHeating = "AMENITY_HEATING";
    public const string AmenityFreshAirVentilation = "AMENITY_FRESH_AIR_VENTILATION";
    public const string AmenityOperableWindows = "AMENITY_OPERABLE_WINDOWS";
    public const string AmenityNaturalLight = "AMENITY_NATURAL_LIGHT";
    public const string AmenityBlackoutBlinds = "AMENITY_BLACKOUT_BLINDS";
    public const string AmenityAmbientLightingControls = "AMENITY_AMBIENT_LIGHTING_CONTROLS";
    public const string AmenityTemperatureControls = "AMENITY_TEMPERATURE_CONTROLS";
    public const string AmenityAirPurifier = "AMENITY_AIR_PURIFIER";
    public const string AmenityHumidityControl = "AMENITY_HUMIDITY_CONTROL";
    public const string AmenityCoffeeMachine = "AMENITY_COFFEE_MACHINE";
    public const string AmenityTeaStation = "AMENITY_TEA_STATION";
    public const string AmenityFilteredWater = "AMENITY_FILTERED_WATER";
    public const string AmenitySparklingWater = "AMENITY_SPARKLING_WATER";
    public const string AmenitySnackBar = "AMENITY_SNACK_BAR";
    public const string AmenityKitchenette = "AMENITY_KITCHENETTE";
    public const string AmenityFullKitchen = "AMENITY_FULL_KITCHEN";
    public const string AmenityRefrigerator = "AMENITY_REFRIGERATOR";
    public const string AmenityMicrowave = "AMENITY_MICROWAVE";
    public const string AmenityDishwasher = "AMENITY_DISHWASHER";
    public const string AmenityCateringSupport = "AMENITY_CATERING_SUPPORT";
    public const string AmenityWheelchairAccessibleEntrance = "AMENITY_WHEELCHAIR_ACCESSIBLE_ENTRANCE";
    public const string AmenityElevatorAccess = "AMENITY_ELEVATOR_ACCESS";
    public const string AmenityAccessibleRestroom = "AMENITY_ACCESSIBLE_RESTROOM";
    public const string AmenityAccessibleDeskHeight = "AMENITY_ACCESSIBLE_DESK_HEIGHT";
    public const string AmenityBrailleSignage = "AMENITY_BRAILLE_SIGNAGE";
    public const string AmenityHearingLoop = "AMENITY_HEARING_LOOP";
    public const string AmenityStepFreePath = "AMENITY_STEP_FREE_PATH";
    public const string AmenityWideDoorways = "AMENITY_WIDE_DOORWAYS";
    public const string AmenityGenderNeutralRestroom = "AMENITY_GENDER_NEUTRAL_RESTROOM";
    public const string AmenityPrayerRoom = "AMENITY_PRAYER_ROOM";
    public const string AmenityAccess247 = "AMENITY_24_7_ACCESS";
    public const string AmenityBusinessHoursAccess = "AMENITY_BUSINESS_HOURS_ACCESS";
    public const string AmenityKeycardEntry = "AMENITY_KEYCARD_ENTRY";
    public const string AmenityBiometricEntry = "AMENITY_BIOMETRIC_ENTRY";
    public const string AmenityReceptionDesk = "AMENITY_RECEPTION_DESK";
    public const string AmenityVisitorManagement = "AMENITY_VISITOR_MANAGEMENT";
    public const string AmenityCctv = "AMENITY_CCTV";
    public const string AmenityOnSiteSecurity = "AMENITY_ON_SITE_SECURITY";
    public const string AmenityLockableRoom = "AMENITY_LOCKABLE_ROOM";
    public const string AmenityLockerStorage = "AMENITY_LOCKER_STORAGE";
    public const string AmenityAlarmSystem = "AMENITY_ALARM_SYSTEM";
    public const string AmenityRestroomsNearby = "AMENITY_RESTROOMS_NEARBY";
    public const string AmenityShowerFacilities = "AMENITY_SHOWER_FACILITIES";
    public const string AmenityEndOfTripFacilities = "AMENITY_END_OF_TRIP_FACILITIES";
    public const string AmenityBikeStorage = "AMENITY_BIKE_STORAGE";
    public const string AmenityLoadingDockAccess = "AMENITY_LOADING_DOCK_ACCESS";
    public const string AmenityFreightElevator = "AMENITY_FREIGHT_ELEVATOR";
    public const string AmenityMailHandling = "AMENITY_MAIL_HANDLING";
    public const string AmenityPackageReceiving = "AMENITY_PACKAGE_RECEIVING";
    public const string AmenityStorageRoom = "AMENITY_STORAGE_ROOM";
    public const string AmenityWasteRecyclingStation = "AMENITY_WASTE_RECYCLING_STATION";
    public const string AmenityOnSiteParking = "AMENITY_ON_SITE_PARKING";
    public const string AmenityReservedParking = "AMENITY_RESERVED_PARKING";
    public const string AmenityEvCharging = "AMENITY_EV_CHARGING";
    public const string AmenityStreetParkingNearby = "AMENITY_STREET_PARKING_NEARBY";
    public const string AmenityPublicTransitNearby = "AMENITY_PUBLIC_TRANSIT_NEARBY";
    public const string AmenityTaxiRideshareZone = "AMENITY_TAXI_RIDESHARE_ZONE";
    public const string AmenityBicycleFriendlyAccess = "AMENITY_BICYCLE_FRIENDLY_ACCESS";
    public const string AmenityGymAccess = "AMENITY_GYM_ACCESS";
    public const string AmenityWellnessRoom = "AMENITY_WELLNESS_ROOM";
    public const string AmenityNapPodRoom = "AMENITY_NAP_POD_ROOM";
    public const string AmenityOutdoorTerrace = "AMENITY_OUTDOOR_TERRACE";
    public const string AmenityGardenPatio = "AMENITY_GARDEN_PATIO";
    public const string AmenityGameLoungeArea = "AMENITY_GAME_LOUNGE_AREA";
    public const string AmenityStandingMeetingZone = "AMENITY_STANDING_MEETING_ZONE";
    public const string AmenityMeditationRoom = "AMENITY_MEDITATION_ROOM";
    public const string AmenityChildcareNearby = "AMENITY_CHILDCARE_NEARBY";
    public const string AmenityFamilyRoom = "AMENITY_FAMILY_ROOM";
    public const string AmenityLactationRoom = "AMENITY_LACTATION_ROOM";
    public const string AmenityPetFriendly = "AMENITY_PET_FRIENDLY";
    public const string AmenityServiceAnimalReady = "AMENITY_SERVICE_ANIMAL_READY";
    public const string AmenityItSupportOnSite = "AMENITY_IT_SUPPORT_ON_SITE";
    public const string AmenityFrontDeskSupport = "AMENITY_FRONT_DESK_SUPPORT";
    public const string AmenityCommunityManager = "AMENITY_COMMUNITY_MANAGER";
    public const string AmenityCleaningService = "AMENITY_CLEANING_SERVICE";
    public const string AmenityAfterHoursSupport = "AMENITY_AFTER_HOURS_SUPPORT";
    public const string AmenityFacilitiesHelpdesk = "AMENITY_FACILITIES_HELPDESK";
    public const string AmenityOnDemandSetup = "AMENITY_ON_DEMAND_SETUP";
    public const string AmenityHourlyBookable = "AMENITY_HOURLY_BOOKABLE";
    public const string AmenityDailyPass = "AMENITY_DAILY_PASS";
    public const string AmenityMonthlyMembership = "AMENITY_MONTHLY_MEMBERSHIP";
    public const string AmenityMinimumBookingDuration = "AMENITY_MINIMUM_BOOKING_DURATION";
    public const string AmenityMaxCapacity = "AMENITY_MAX_CAPACITY";
    public const string AmenityCancellationFlexibility = "AMENITY_CANCELLATION_FLEXIBILITY";
    public const string AmenityRefundableBooking = "AMENITY_REFUNDABLE_BOOKING";
    public const string AmenityDepositRequired = "AMENITY_DEPOSIT_REQUIRED";
    public const string AmenityLeadTimeRequirement = "AMENITY_LEAD_TIME_REQUIREMENT";
    public const string AmenityCheckInRequired = "AMENITY_CHECK_IN_REQUIRED";
    public const string AmenityHostApprovalRequired = "AMENITY_HOST_APPROVAL_REQUIRED";
    public const string AmenityDeskPhone = "AMENITY_DESK_PHONE";
    public const string AmenityKeyboardMouseIncluded = "AMENITY_KEYBOARD_MOUSE_INCLUDED";
    public const string AmenityMonitorArm = "AMENITY_MONITOR_ARM";
    public const string AmenityBoardroomLayout = "AMENITY_BOARDROOM_LAYOUT";
    public const string AmenityClassroomLayout = "AMENITY_CLASSROOM_LAYOUT";
    public const string AmenityHybridReady = "AMENITY_HYBRID_READY";
    public const string AmenityRecordingEnabled = "AMENITY_RECORDING_ENABLED";
    public const string AmenityStage = "AMENITY_STAGE";
    public const string AmenityPaSystem = "AMENITY_PA_SYSTEM";
    public const string AmenityLightingRig = "AMENITY_LIGHTING_RIG";
    public const string AmenityMovableSeating = "AMENITY_MOVABLE_SEATING";
    public const string AmenityEventStaffSupport = "AMENITY_EVENT_STAFF_SUPPORT";
    public const string AmenitySoundBooth = "AMENITY_SOUND_BOOTH";
    public const string AmenityGreenScreen = "AMENITY_GREEN_SCREEN";
    public const string AmenitySpecializedToolsEquipment = "AMENITY_SPECIALIZED_TOOLS_EQUIPMENT";
    public const string AmenitySafetyComplianceKit = "AMENITY_SAFETY_COMPLIANCE_KIT";

    /// <summary>
    ///     The set of all resource-type tag type constants.
    ///     Use for <c>Contains</c> checks rather than re-declaring the set in each consumer.
    /// </summary>
    public static readonly HashSet<string> ResourceTagTypes =
    [
        ResourceDesk,
        ResourceRoom,
        ResourceParking,
        ResourceOthers,
        ResourceEntireLocation,
    ];

    public static readonly IReadOnlyList<OrganizationTagType> ResourceTypes =
    [
        OrganizationTagType.ResourceDesk,
        OrganizationTagType.ResourceRoom,
        OrganizationTagType.ResourceParking,
        OrganizationTagType.ResourceOthers,
        OrganizationTagType.ResourceEntireLocation,
    ];

    public static readonly IReadOnlyList<OrganizationTagType> LocationSpaceTypes =
    [
        OrganizationTagType.LocationSpaceTypeCarParkSpace,
        OrganizationTagType.LocationSpaceTypeEventSpace,
        OrganizationTagType.LocationSpaceTypeMeetingSpace,
        OrganizationTagType.LocationSpaceTypeOfficeSpace,
        OrganizationTagType.LocationSpaceTypeRetailSpace,
        OrganizationTagType.LocationSpaceTypeStorageSpace,
        OrganizationTagType.LocationSpaceTypeStudioSpace,
        OrganizationTagType.LocationSpaceTypeCommercialKitchen,
        OrganizationTagType.LocationSpaceTypeShootLocation,
        OrganizationTagType.LocationSpaceTypeOthers,
    ];

    public static readonly IReadOnlyList<OrganizationTagType> Amenities =
    [
        OrganizationTagType.AmenityHighSpeedWifi,
        OrganizationTagType.AmenityDedicatedVlan,
        OrganizationTagType.AmenityWiredEthernet,
        OrganizationTagType.AmenityGuestNetwork,
        OrganizationTagType.AmenityVpnSupport,
        OrganizationTagType.AmenityBackupInternet,
        OrganizationTagType.AmenityNetworkPrinting,
        OrganizationTagType.AmenitySecureSsid,
        OrganizationTagType.AmenityPublicIpOption,
        OrganizationTagType.AmenityStandardPowerOutlets,
        OrganizationTagType.AmenityUsbAPorts,
        OrganizationTagType.AmenityUsbCPorts,
        OrganizationTagType.AmenityWirelessCharging,
        OrganizationTagType.AmenityPowerStrips,
        OrganizationTagType.AmenityUpsBackedPower,
        OrganizationTagType.AmenityMonitorDockingStation,
        OrganizationTagType.AmenityLaptopStandAvailability,
        OrganizationTagType.AmenityAdjustableDesk,
        OrganizationTagType.AmenityStandingDesk,
        OrganizationTagType.AmenityFixedDesk,
        OrganizationTagType.AmenityErgonomicChair,
        OrganizationTagType.AmenityExecutiveChair,
        OrganizationTagType.AmenityDualMonitorSetup,
        OrganizationTagType.AmenityPrivacyDeskDivider,
        OrganizationTagType.AmenityLockablePedestal,
        OrganizationTagType.AmenityWhiteboardAtDesk,
        OrganizationTagType.AmenityTaskLamp,
        OrganizationTagType.AmenityWhiteboard,
        OrganizationTagType.AmenityGlassBoard,
        OrganizationTagType.AmenityFlipChart,
        OrganizationTagType.AmenityMarkersIncluded,
        OrganizationTagType.AmenityProjector,
        OrganizationTagType.AmenityLargeDisplay,
        OrganizationTagType.AmenityHdmiUsbCCasting,
        OrganizationTagType.AmenityVideoConferencingKit,
        OrganizationTagType.AmenitySpeakerphone,
        OrganizationTagType.AmenityRoomCamera,
        OrganizationTagType.AmenityConferenceTable,
        OrganizationTagType.AmenityBreakoutArea,
        OrganizationTagType.AmenityAcousticTreatment,
        OrganizationTagType.AmenitySoundproofRoom,
        OrganizationTagType.AmenityPhoneBooth,
        OrganizationTagType.AmenityQuietZone,
        OrganizationTagType.AmenityFocusRoom,
        OrganizationTagType.AmenityConfidentialMeetingRoom,
        OrganizationTagType.AmenityNoiseCancellingPanels,
        OrganizationTagType.AmenityAirConditioning,
        OrganizationTagType.AmenityHeating,
        OrganizationTagType.AmenityFreshAirVentilation,
        OrganizationTagType.AmenityOperableWindows,
        OrganizationTagType.AmenityNaturalLight,
        OrganizationTagType.AmenityBlackoutBlinds,
        OrganizationTagType.AmenityAmbientLightingControls,
        OrganizationTagType.AmenityTemperatureControls,
        OrganizationTagType.AmenityAirPurifier,
        OrganizationTagType.AmenityHumidityControl,
        OrganizationTagType.AmenityCoffeeMachine,
        OrganizationTagType.AmenityTeaStation,
        OrganizationTagType.AmenityFilteredWater,
        OrganizationTagType.AmenitySparklingWater,
        OrganizationTagType.AmenitySnackBar,
        OrganizationTagType.AmenityKitchenette,
        OrganizationTagType.AmenityFullKitchen,
        OrganizationTagType.AmenityRefrigerator,
        OrganizationTagType.AmenityMicrowave,
        OrganizationTagType.AmenityDishwasher,
        OrganizationTagType.AmenityCateringSupport,
        OrganizationTagType.AmenityWheelchairAccessibleEntrance,
        OrganizationTagType.AmenityElevatorAccess,
        OrganizationTagType.AmenityAccessibleRestroom,
        OrganizationTagType.AmenityAccessibleDeskHeight,
        OrganizationTagType.AmenityBrailleSignage,
        OrganizationTagType.AmenityHearingLoop,
        OrganizationTagType.AmenityStepFreePath,
        OrganizationTagType.AmenityWideDoorways,
        OrganizationTagType.AmenityGenderNeutralRestroom,
        OrganizationTagType.AmenityPrayerRoom,
        OrganizationTagType.AmenityAccess247,
        OrganizationTagType.AmenityBusinessHoursAccess,
        OrganizationTagType.AmenityKeycardEntry,
        OrganizationTagType.AmenityBiometricEntry,
        OrganizationTagType.AmenityReceptionDesk,
        OrganizationTagType.AmenityVisitorManagement,
        OrganizationTagType.AmenityCctv,
        OrganizationTagType.AmenityOnSiteSecurity,
        OrganizationTagType.AmenityLockableRoom,
        OrganizationTagType.AmenityLockerStorage,
        OrganizationTagType.AmenityAlarmSystem,
        OrganizationTagType.AmenityRestroomsNearby,
        OrganizationTagType.AmenityShowerFacilities,
        OrganizationTagType.AmenityEndOfTripFacilities,
        OrganizationTagType.AmenityBikeStorage,
        OrganizationTagType.AmenityLoadingDockAccess,
        OrganizationTagType.AmenityFreightElevator,
        OrganizationTagType.AmenityMailHandling,
        OrganizationTagType.AmenityPackageReceiving,
        OrganizationTagType.AmenityStorageRoom,
        OrganizationTagType.AmenityWasteRecyclingStation,
        OrganizationTagType.AmenityOnSiteParking,
        OrganizationTagType.AmenityReservedParking,
        OrganizationTagType.AmenityEvCharging,
        OrganizationTagType.AmenityStreetParkingNearby,
        OrganizationTagType.AmenityPublicTransitNearby,
        OrganizationTagType.AmenityTaxiRideshareZone,
        OrganizationTagType.AmenityBicycleFriendlyAccess,
        OrganizationTagType.AmenityGymAccess,
        OrganizationTagType.AmenityWellnessRoom,
        OrganizationTagType.AmenityNapPodRoom,
        OrganizationTagType.AmenityOutdoorTerrace,
        OrganizationTagType.AmenityGardenPatio,
        OrganizationTagType.AmenityGameLoungeArea,
        OrganizationTagType.AmenityStandingMeetingZone,
        OrganizationTagType.AmenityMeditationRoom,
        OrganizationTagType.AmenityChildcareNearby,
        OrganizationTagType.AmenityFamilyRoom,
        OrganizationTagType.AmenityLactationRoom,
        OrganizationTagType.AmenityPetFriendly,
        OrganizationTagType.AmenityServiceAnimalReady,
        OrganizationTagType.AmenityItSupportOnSite,
        OrganizationTagType.AmenityFrontDeskSupport,
        OrganizationTagType.AmenityCommunityManager,
        OrganizationTagType.AmenityCleaningService,
        OrganizationTagType.AmenityAfterHoursSupport,
        OrganizationTagType.AmenityFacilitiesHelpdesk,
        OrganizationTagType.AmenityOnDemandSetup,
        OrganizationTagType.AmenityHourlyBookable,
        OrganizationTagType.AmenityDailyPass,
        OrganizationTagType.AmenityMonthlyMembership,
        OrganizationTagType.AmenityMinimumBookingDuration,
        OrganizationTagType.AmenityMaxCapacity,
        OrganizationTagType.AmenityCancellationFlexibility,
        OrganizationTagType.AmenityRefundableBooking,
        OrganizationTagType.AmenityDepositRequired,
        OrganizationTagType.AmenityLeadTimeRequirement,
        OrganizationTagType.AmenityCheckInRequired,
        OrganizationTagType.AmenityHostApprovalRequired,
        OrganizationTagType.AmenityDeskPhone,
        OrganizationTagType.AmenityKeyboardMouseIncluded,
        OrganizationTagType.AmenityMonitorArm,
        OrganizationTagType.AmenityBoardroomLayout,
        OrganizationTagType.AmenityClassroomLayout,
        OrganizationTagType.AmenityHybridReady,
        OrganizationTagType.AmenityRecordingEnabled,
        OrganizationTagType.AmenityStage,
        OrganizationTagType.AmenityPaSystem,
        OrganizationTagType.AmenityLightingRig,
        OrganizationTagType.AmenityMovableSeating,
        OrganizationTagType.AmenityEventStaffSupport,
        OrganizationTagType.AmenitySoundBooth,
        OrganizationTagType.AmenityGreenScreen,
        OrganizationTagType.AmenitySpecializedToolsEquipment,
        OrganizationTagType.AmenitySafetyComplianceKit,
    ];
}

public static class OrganizationTagTypeExtensions
{
    extension(string src)
    {
        public OrganizationTagType ToOrganizationTagType() =>
            src switch
            {
                OrganizationTagTypeConstants.Custom => OrganizationTagType.Custom,
                OrganizationTagTypeConstants.Zone => OrganizationTagType.Zone,
                OrganizationTagTypeConstants.Product => OrganizationTagType.Product,

                OrganizationTagTypeConstants.ResourceDesk => OrganizationTagType.ResourceDesk,
                OrganizationTagTypeConstants.ResourceRoom => OrganizationTagType.ResourceRoom,
                OrganizationTagTypeConstants.ResourceParking => OrganizationTagType.ResourceParking,
                OrganizationTagTypeConstants.ResourceOthers => OrganizationTagType.ResourceOthers,
                OrganizationTagTypeConstants.ResourceEntireLocation => OrganizationTagType.ResourceEntireLocation,

                OrganizationTagTypeConstants.LocationSpaceTypeCarParkSpace => OrganizationTagType.LocationSpaceTypeCarParkSpace,
                OrganizationTagTypeConstants.LocationSpaceTypeEventSpace => OrganizationTagType.LocationSpaceTypeEventSpace,
                OrganizationTagTypeConstants.LocationSpaceTypeMeetingSpace => OrganizationTagType.LocationSpaceTypeMeetingSpace,
                OrganizationTagTypeConstants.LocationSpaceTypeOfficeSpace => OrganizationTagType.LocationSpaceTypeOfficeSpace,
                OrganizationTagTypeConstants.LocationSpaceTypeRetailSpace => OrganizationTagType.LocationSpaceTypeRetailSpace,
                OrganizationTagTypeConstants.LocationSpaceTypeStorageSpace => OrganizationTagType.LocationSpaceTypeStorageSpace,
                OrganizationTagTypeConstants.LocationSpaceTypeStudioSpace => OrganizationTagType.LocationSpaceTypeStudioSpace,
                OrganizationTagTypeConstants.LocationSpaceTypeCommercialKitchen => OrganizationTagType.LocationSpaceTypeCommercialKitchen,
                OrganizationTagTypeConstants.LocationSpaceTypeShootLocation => OrganizationTagType.LocationSpaceTypeShootLocation,
                OrganizationTagTypeConstants.LocationSpaceTypeOthers => OrganizationTagType.LocationSpaceTypeOthers,

                OrganizationTagTypeConstants.AmenityHighSpeedWifi => OrganizationTagType.AmenityHighSpeedWifi,
                OrganizationTagTypeConstants.AmenityDedicatedVlan => OrganizationTagType.AmenityDedicatedVlan,
                OrganizationTagTypeConstants.AmenityWiredEthernet => OrganizationTagType.AmenityWiredEthernet,
                OrganizationTagTypeConstants.AmenityGuestNetwork => OrganizationTagType.AmenityGuestNetwork,
                OrganizationTagTypeConstants.AmenityVpnSupport => OrganizationTagType.AmenityVpnSupport,
                OrganizationTagTypeConstants.AmenityBackupInternet => OrganizationTagType.AmenityBackupInternet,
                OrganizationTagTypeConstants.AmenityNetworkPrinting => OrganizationTagType.AmenityNetworkPrinting,
                OrganizationTagTypeConstants.AmenitySecureSsid => OrganizationTagType.AmenitySecureSsid,
                OrganizationTagTypeConstants.AmenityPublicIpOption => OrganizationTagType.AmenityPublicIpOption,
                OrganizationTagTypeConstants.AmenityStandardPowerOutlets => OrganizationTagType.AmenityStandardPowerOutlets,
                OrganizationTagTypeConstants.AmenityUsbAPorts => OrganizationTagType.AmenityUsbAPorts,
                OrganizationTagTypeConstants.AmenityUsbCPorts => OrganizationTagType.AmenityUsbCPorts,
                OrganizationTagTypeConstants.AmenityWirelessCharging => OrganizationTagType.AmenityWirelessCharging,
                OrganizationTagTypeConstants.AmenityPowerStrips => OrganizationTagType.AmenityPowerStrips,
                OrganizationTagTypeConstants.AmenityUpsBackedPower => OrganizationTagType.AmenityUpsBackedPower,
                OrganizationTagTypeConstants.AmenityMonitorDockingStation => OrganizationTagType.AmenityMonitorDockingStation,
                OrganizationTagTypeConstants.AmenityLaptopStandAvailability => OrganizationTagType.AmenityLaptopStandAvailability,
                OrganizationTagTypeConstants.AmenityAdjustableDesk => OrganizationTagType.AmenityAdjustableDesk,
                OrganizationTagTypeConstants.AmenityStandingDesk => OrganizationTagType.AmenityStandingDesk,
                OrganizationTagTypeConstants.AmenityFixedDesk => OrganizationTagType.AmenityFixedDesk,
                OrganizationTagTypeConstants.AmenityErgonomicChair => OrganizationTagType.AmenityErgonomicChair,
                OrganizationTagTypeConstants.AmenityExecutiveChair => OrganizationTagType.AmenityExecutiveChair,
                OrganizationTagTypeConstants.AmenityDualMonitorSetup => OrganizationTagType.AmenityDualMonitorSetup,
                OrganizationTagTypeConstants.AmenityPrivacyDeskDivider => OrganizationTagType.AmenityPrivacyDeskDivider,
                OrganizationTagTypeConstants.AmenityLockablePedestal => OrganizationTagType.AmenityLockablePedestal,
                OrganizationTagTypeConstants.AmenityWhiteboardAtDesk => OrganizationTagType.AmenityWhiteboardAtDesk,
                OrganizationTagTypeConstants.AmenityTaskLamp => OrganizationTagType.AmenityTaskLamp,
                OrganizationTagTypeConstants.AmenityWhiteboard => OrganizationTagType.AmenityWhiteboard,
                OrganizationTagTypeConstants.AmenityGlassBoard => OrganizationTagType.AmenityGlassBoard,
                OrganizationTagTypeConstants.AmenityFlipChart => OrganizationTagType.AmenityFlipChart,
                OrganizationTagTypeConstants.AmenityMarkersIncluded => OrganizationTagType.AmenityMarkersIncluded,
                OrganizationTagTypeConstants.AmenityProjector => OrganizationTagType.AmenityProjector,
                OrganizationTagTypeConstants.AmenityLargeDisplay => OrganizationTagType.AmenityLargeDisplay,
                OrganizationTagTypeConstants.AmenityHdmiUsbCCasting => OrganizationTagType.AmenityHdmiUsbCCasting,
                OrganizationTagTypeConstants.AmenityVideoConferencingKit => OrganizationTagType.AmenityVideoConferencingKit,
                OrganizationTagTypeConstants.AmenitySpeakerphone => OrganizationTagType.AmenitySpeakerphone,
                OrganizationTagTypeConstants.AmenityRoomCamera => OrganizationTagType.AmenityRoomCamera,
                OrganizationTagTypeConstants.AmenityConferenceTable => OrganizationTagType.AmenityConferenceTable,
                OrganizationTagTypeConstants.AmenityBreakoutArea => OrganizationTagType.AmenityBreakoutArea,
                OrganizationTagTypeConstants.AmenityAcousticTreatment => OrganizationTagType.AmenityAcousticTreatment,
                OrganizationTagTypeConstants.AmenitySoundproofRoom => OrganizationTagType.AmenitySoundproofRoom,
                OrganizationTagTypeConstants.AmenityPhoneBooth => OrganizationTagType.AmenityPhoneBooth,
                OrganizationTagTypeConstants.AmenityQuietZone => OrganizationTagType.AmenityQuietZone,
                OrganizationTagTypeConstants.AmenityFocusRoom => OrganizationTagType.AmenityFocusRoom,
                OrganizationTagTypeConstants.AmenityConfidentialMeetingRoom => OrganizationTagType.AmenityConfidentialMeetingRoom,
                OrganizationTagTypeConstants.AmenityNoiseCancellingPanels => OrganizationTagType.AmenityNoiseCancellingPanels,
                OrganizationTagTypeConstants.AmenityAirConditioning => OrganizationTagType.AmenityAirConditioning,
                OrganizationTagTypeConstants.AmenityHeating => OrganizationTagType.AmenityHeating,
                OrganizationTagTypeConstants.AmenityFreshAirVentilation => OrganizationTagType.AmenityFreshAirVentilation,
                OrganizationTagTypeConstants.AmenityOperableWindows => OrganizationTagType.AmenityOperableWindows,
                OrganizationTagTypeConstants.AmenityNaturalLight => OrganizationTagType.AmenityNaturalLight,
                OrganizationTagTypeConstants.AmenityBlackoutBlinds => OrganizationTagType.AmenityBlackoutBlinds,
                OrganizationTagTypeConstants.AmenityAmbientLightingControls => OrganizationTagType.AmenityAmbientLightingControls,
                OrganizationTagTypeConstants.AmenityTemperatureControls => OrganizationTagType.AmenityTemperatureControls,
                OrganizationTagTypeConstants.AmenityAirPurifier => OrganizationTagType.AmenityAirPurifier,
                OrganizationTagTypeConstants.AmenityHumidityControl => OrganizationTagType.AmenityHumidityControl,
                OrganizationTagTypeConstants.AmenityCoffeeMachine => OrganizationTagType.AmenityCoffeeMachine,
                OrganizationTagTypeConstants.AmenityTeaStation => OrganizationTagType.AmenityTeaStation,
                OrganizationTagTypeConstants.AmenityFilteredWater => OrganizationTagType.AmenityFilteredWater,
                OrganizationTagTypeConstants.AmenitySparklingWater => OrganizationTagType.AmenitySparklingWater,
                OrganizationTagTypeConstants.AmenitySnackBar => OrganizationTagType.AmenitySnackBar,
                OrganizationTagTypeConstants.AmenityKitchenette => OrganizationTagType.AmenityKitchenette,
                OrganizationTagTypeConstants.AmenityFullKitchen => OrganizationTagType.AmenityFullKitchen,
                OrganizationTagTypeConstants.AmenityRefrigerator => OrganizationTagType.AmenityRefrigerator,
                OrganizationTagTypeConstants.AmenityMicrowave => OrganizationTagType.AmenityMicrowave,
                OrganizationTagTypeConstants.AmenityDishwasher => OrganizationTagType.AmenityDishwasher,
                OrganizationTagTypeConstants.AmenityCateringSupport => OrganizationTagType.AmenityCateringSupport,
                OrganizationTagTypeConstants.AmenityWheelchairAccessibleEntrance => OrganizationTagType.AmenityWheelchairAccessibleEntrance,
                OrganizationTagTypeConstants.AmenityElevatorAccess => OrganizationTagType.AmenityElevatorAccess,
                OrganizationTagTypeConstants.AmenityAccessibleRestroom => OrganizationTagType.AmenityAccessibleRestroom,
                OrganizationTagTypeConstants.AmenityAccessibleDeskHeight => OrganizationTagType.AmenityAccessibleDeskHeight,
                OrganizationTagTypeConstants.AmenityBrailleSignage => OrganizationTagType.AmenityBrailleSignage,
                OrganizationTagTypeConstants.AmenityHearingLoop => OrganizationTagType.AmenityHearingLoop,
                OrganizationTagTypeConstants.AmenityStepFreePath => OrganizationTagType.AmenityStepFreePath,
                OrganizationTagTypeConstants.AmenityWideDoorways => OrganizationTagType.AmenityWideDoorways,
                OrganizationTagTypeConstants.AmenityGenderNeutralRestroom => OrganizationTagType.AmenityGenderNeutralRestroom,
                OrganizationTagTypeConstants.AmenityPrayerRoom => OrganizationTagType.AmenityPrayerRoom,
                OrganizationTagTypeConstants.AmenityAccess247 => OrganizationTagType.AmenityAccess247,
                OrganizationTagTypeConstants.AmenityBusinessHoursAccess => OrganizationTagType.AmenityBusinessHoursAccess,
                OrganizationTagTypeConstants.AmenityKeycardEntry => OrganizationTagType.AmenityKeycardEntry,
                OrganizationTagTypeConstants.AmenityBiometricEntry => OrganizationTagType.AmenityBiometricEntry,
                OrganizationTagTypeConstants.AmenityReceptionDesk => OrganizationTagType.AmenityReceptionDesk,
                OrganizationTagTypeConstants.AmenityVisitorManagement => OrganizationTagType.AmenityVisitorManagement,
                OrganizationTagTypeConstants.AmenityCctv => OrganizationTagType.AmenityCctv,
                OrganizationTagTypeConstants.AmenityOnSiteSecurity => OrganizationTagType.AmenityOnSiteSecurity,
                OrganizationTagTypeConstants.AmenityLockableRoom => OrganizationTagType.AmenityLockableRoom,
                OrganizationTagTypeConstants.AmenityLockerStorage => OrganizationTagType.AmenityLockerStorage,
                OrganizationTagTypeConstants.AmenityAlarmSystem => OrganizationTagType.AmenityAlarmSystem,
                OrganizationTagTypeConstants.AmenityRestroomsNearby => OrganizationTagType.AmenityRestroomsNearby,
                OrganizationTagTypeConstants.AmenityShowerFacilities => OrganizationTagType.AmenityShowerFacilities,
                OrganizationTagTypeConstants.AmenityEndOfTripFacilities => OrganizationTagType.AmenityEndOfTripFacilities,
                OrganizationTagTypeConstants.AmenityBikeStorage => OrganizationTagType.AmenityBikeStorage,
                OrganizationTagTypeConstants.AmenityLoadingDockAccess => OrganizationTagType.AmenityLoadingDockAccess,
                OrganizationTagTypeConstants.AmenityFreightElevator => OrganizationTagType.AmenityFreightElevator,
                OrganizationTagTypeConstants.AmenityMailHandling => OrganizationTagType.AmenityMailHandling,
                OrganizationTagTypeConstants.AmenityPackageReceiving => OrganizationTagType.AmenityPackageReceiving,
                OrganizationTagTypeConstants.AmenityStorageRoom => OrganizationTagType.AmenityStorageRoom,
                OrganizationTagTypeConstants.AmenityWasteRecyclingStation => OrganizationTagType.AmenityWasteRecyclingStation,
                OrganizationTagTypeConstants.AmenityOnSiteParking => OrganizationTagType.AmenityOnSiteParking,
                OrganizationTagTypeConstants.AmenityReservedParking => OrganizationTagType.AmenityReservedParking,
                OrganizationTagTypeConstants.AmenityEvCharging => OrganizationTagType.AmenityEvCharging,
                OrganizationTagTypeConstants.AmenityStreetParkingNearby => OrganizationTagType.AmenityStreetParkingNearby,
                OrganizationTagTypeConstants.AmenityPublicTransitNearby => OrganizationTagType.AmenityPublicTransitNearby,
                OrganizationTagTypeConstants.AmenityTaxiRideshareZone => OrganizationTagType.AmenityTaxiRideshareZone,
                OrganizationTagTypeConstants.AmenityBicycleFriendlyAccess => OrganizationTagType.AmenityBicycleFriendlyAccess,
                OrganizationTagTypeConstants.AmenityGymAccess => OrganizationTagType.AmenityGymAccess,
                OrganizationTagTypeConstants.AmenityWellnessRoom => OrganizationTagType.AmenityWellnessRoom,
                OrganizationTagTypeConstants.AmenityNapPodRoom => OrganizationTagType.AmenityNapPodRoom,
                OrganizationTagTypeConstants.AmenityOutdoorTerrace => OrganizationTagType.AmenityOutdoorTerrace,
                OrganizationTagTypeConstants.AmenityGardenPatio => OrganizationTagType.AmenityGardenPatio,
                OrganizationTagTypeConstants.AmenityGameLoungeArea => OrganizationTagType.AmenityGameLoungeArea,
                OrganizationTagTypeConstants.AmenityStandingMeetingZone => OrganizationTagType.AmenityStandingMeetingZone,
                OrganizationTagTypeConstants.AmenityMeditationRoom => OrganizationTagType.AmenityMeditationRoom,
                OrganizationTagTypeConstants.AmenityChildcareNearby => OrganizationTagType.AmenityChildcareNearby,
                OrganizationTagTypeConstants.AmenityFamilyRoom => OrganizationTagType.AmenityFamilyRoom,
                OrganizationTagTypeConstants.AmenityLactationRoom => OrganizationTagType.AmenityLactationRoom,
                OrganizationTagTypeConstants.AmenityPetFriendly => OrganizationTagType.AmenityPetFriendly,
                OrganizationTagTypeConstants.AmenityServiceAnimalReady => OrganizationTagType.AmenityServiceAnimalReady,
                OrganizationTagTypeConstants.AmenityItSupportOnSite => OrganizationTagType.AmenityItSupportOnSite,
                OrganizationTagTypeConstants.AmenityFrontDeskSupport => OrganizationTagType.AmenityFrontDeskSupport,
                OrganizationTagTypeConstants.AmenityCommunityManager => OrganizationTagType.AmenityCommunityManager,
                OrganizationTagTypeConstants.AmenityCleaningService => OrganizationTagType.AmenityCleaningService,
                OrganizationTagTypeConstants.AmenityAfterHoursSupport => OrganizationTagType.AmenityAfterHoursSupport,
                OrganizationTagTypeConstants.AmenityFacilitiesHelpdesk => OrganizationTagType.AmenityFacilitiesHelpdesk,
                OrganizationTagTypeConstants.AmenityOnDemandSetup => OrganizationTagType.AmenityOnDemandSetup,
                OrganizationTagTypeConstants.AmenityHourlyBookable => OrganizationTagType.AmenityHourlyBookable,
                OrganizationTagTypeConstants.AmenityDailyPass => OrganizationTagType.AmenityDailyPass,
                OrganizationTagTypeConstants.AmenityMonthlyMembership => OrganizationTagType.AmenityMonthlyMembership,
                OrganizationTagTypeConstants.AmenityMinimumBookingDuration => OrganizationTagType.AmenityMinimumBookingDuration,
                OrganizationTagTypeConstants.AmenityMaxCapacity => OrganizationTagType.AmenityMaxCapacity,
                OrganizationTagTypeConstants.AmenityCancellationFlexibility => OrganizationTagType.AmenityCancellationFlexibility,
                OrganizationTagTypeConstants.AmenityRefundableBooking => OrganizationTagType.AmenityRefundableBooking,
                OrganizationTagTypeConstants.AmenityDepositRequired => OrganizationTagType.AmenityDepositRequired,
                OrganizationTagTypeConstants.AmenityLeadTimeRequirement => OrganizationTagType.AmenityLeadTimeRequirement,
                OrganizationTagTypeConstants.AmenityCheckInRequired => OrganizationTagType.AmenityCheckInRequired,
                OrganizationTagTypeConstants.AmenityHostApprovalRequired => OrganizationTagType.AmenityHostApprovalRequired,
                OrganizationTagTypeConstants.AmenityDeskPhone => OrganizationTagType.AmenityDeskPhone,
                OrganizationTagTypeConstants.AmenityKeyboardMouseIncluded => OrganizationTagType.AmenityKeyboardMouseIncluded,
                OrganizationTagTypeConstants.AmenityMonitorArm => OrganizationTagType.AmenityMonitorArm,
                OrganizationTagTypeConstants.AmenityBoardroomLayout => OrganizationTagType.AmenityBoardroomLayout,
                OrganizationTagTypeConstants.AmenityClassroomLayout => OrganizationTagType.AmenityClassroomLayout,
                OrganizationTagTypeConstants.AmenityHybridReady => OrganizationTagType.AmenityHybridReady,
                OrganizationTagTypeConstants.AmenityRecordingEnabled => OrganizationTagType.AmenityRecordingEnabled,
                OrganizationTagTypeConstants.AmenityStage => OrganizationTagType.AmenityStage,
                OrganizationTagTypeConstants.AmenityPaSystem => OrganizationTagType.AmenityPaSystem,
                OrganizationTagTypeConstants.AmenityLightingRig => OrganizationTagType.AmenityLightingRig,
                OrganizationTagTypeConstants.AmenityMovableSeating => OrganizationTagType.AmenityMovableSeating,
                OrganizationTagTypeConstants.AmenityEventStaffSupport => OrganizationTagType.AmenityEventStaffSupport,
                OrganizationTagTypeConstants.AmenitySoundBooth => OrganizationTagType.AmenitySoundBooth,
                OrganizationTagTypeConstants.AmenityGreenScreen => OrganizationTagType.AmenityGreenScreen,
                OrganizationTagTypeConstants.AmenitySpecializedToolsEquipment => OrganizationTagType.AmenitySpecializedToolsEquipment,
                OrganizationTagTypeConstants.AmenitySafetyComplianceKit => OrganizationTagType.AmenitySafetyComplianceKit,

                _ => throw new ArgumentOutOfRangeException(null,
                    "Unexpected value encountered. Update enum mapping or caller input to include this case."),
            };
    }

    extension(string? src)
    {
        public OrganizationTagType? ToNullableOrganizationTagType() =>
            string.IsNullOrWhiteSpace(src)
                ? null
                : src.ToOrganizationTagType();
    }

    extension(OrganizationTagType src)
    {
        public string ToOrganizationTagType() =>
            src switch
            {
                OrganizationTagType.Custom => OrganizationTagTypeConstants.Custom,
                OrganizationTagType.Zone => OrganizationTagTypeConstants.Zone,
                OrganizationTagType.Product => OrganizationTagTypeConstants.Product,

                OrganizationTagType.ResourceDesk => OrganizationTagTypeConstants.ResourceDesk,
                OrganizationTagType.ResourceRoom => OrganizationTagTypeConstants.ResourceRoom,
                OrganizationTagType.ResourceParking => OrganizationTagTypeConstants.ResourceParking,
                OrganizationTagType.ResourceOthers => OrganizationTagTypeConstants.ResourceOthers,
                OrganizationTagType.ResourceEntireLocation => OrganizationTagTypeConstants.ResourceEntireLocation,

                OrganizationTagType.LocationSpaceTypeCarParkSpace => OrganizationTagTypeConstants.LocationSpaceTypeCarParkSpace,
                OrganizationTagType.LocationSpaceTypeEventSpace => OrganizationTagTypeConstants.LocationSpaceTypeEventSpace,
                OrganizationTagType.LocationSpaceTypeMeetingSpace => OrganizationTagTypeConstants.LocationSpaceTypeMeetingSpace,
                OrganizationTagType.LocationSpaceTypeOfficeSpace => OrganizationTagTypeConstants.LocationSpaceTypeOfficeSpace,
                OrganizationTagType.LocationSpaceTypeRetailSpace => OrganizationTagTypeConstants.LocationSpaceTypeRetailSpace,
                OrganizationTagType.LocationSpaceTypeStorageSpace => OrganizationTagTypeConstants.LocationSpaceTypeStorageSpace,
                OrganizationTagType.LocationSpaceTypeStudioSpace => OrganizationTagTypeConstants.LocationSpaceTypeStudioSpace,
                OrganizationTagType.LocationSpaceTypeCommercialKitchen => OrganizationTagTypeConstants.LocationSpaceTypeCommercialKitchen,
                OrganizationTagType.LocationSpaceTypeShootLocation => OrganizationTagTypeConstants.LocationSpaceTypeShootLocation,
                OrganizationTagType.LocationSpaceTypeOthers => OrganizationTagTypeConstants.LocationSpaceTypeOthers,

                OrganizationTagType.AmenityHighSpeedWifi => OrganizationTagTypeConstants.AmenityHighSpeedWifi,
                OrganizationTagType.AmenityDedicatedVlan => OrganizationTagTypeConstants.AmenityDedicatedVlan,
                OrganizationTagType.AmenityWiredEthernet => OrganizationTagTypeConstants.AmenityWiredEthernet,
                OrganizationTagType.AmenityGuestNetwork => OrganizationTagTypeConstants.AmenityGuestNetwork,
                OrganizationTagType.AmenityVpnSupport => OrganizationTagTypeConstants.AmenityVpnSupport,
                OrganizationTagType.AmenityBackupInternet => OrganizationTagTypeConstants.AmenityBackupInternet,
                OrganizationTagType.AmenityNetworkPrinting => OrganizationTagTypeConstants.AmenityNetworkPrinting,
                OrganizationTagType.AmenitySecureSsid => OrganizationTagTypeConstants.AmenitySecureSsid,
                OrganizationTagType.AmenityPublicIpOption => OrganizationTagTypeConstants.AmenityPublicIpOption,
                OrganizationTagType.AmenityStandardPowerOutlets => OrganizationTagTypeConstants.AmenityStandardPowerOutlets,
                OrganizationTagType.AmenityUsbAPorts => OrganizationTagTypeConstants.AmenityUsbAPorts,
                OrganizationTagType.AmenityUsbCPorts => OrganizationTagTypeConstants.AmenityUsbCPorts,
                OrganizationTagType.AmenityWirelessCharging => OrganizationTagTypeConstants.AmenityWirelessCharging,
                OrganizationTagType.AmenityPowerStrips => OrganizationTagTypeConstants.AmenityPowerStrips,
                OrganizationTagType.AmenityUpsBackedPower => OrganizationTagTypeConstants.AmenityUpsBackedPower,
                OrganizationTagType.AmenityMonitorDockingStation => OrganizationTagTypeConstants.AmenityMonitorDockingStation,
                OrganizationTagType.AmenityLaptopStandAvailability => OrganizationTagTypeConstants.AmenityLaptopStandAvailability,
                OrganizationTagType.AmenityAdjustableDesk => OrganizationTagTypeConstants.AmenityAdjustableDesk,
                OrganizationTagType.AmenityStandingDesk => OrganizationTagTypeConstants.AmenityStandingDesk,
                OrganizationTagType.AmenityFixedDesk => OrganizationTagTypeConstants.AmenityFixedDesk,
                OrganizationTagType.AmenityErgonomicChair => OrganizationTagTypeConstants.AmenityErgonomicChair,
                OrganizationTagType.AmenityExecutiveChair => OrganizationTagTypeConstants.AmenityExecutiveChair,
                OrganizationTagType.AmenityDualMonitorSetup => OrganizationTagTypeConstants.AmenityDualMonitorSetup,
                OrganizationTagType.AmenityPrivacyDeskDivider => OrganizationTagTypeConstants.AmenityPrivacyDeskDivider,
                OrganizationTagType.AmenityLockablePedestal => OrganizationTagTypeConstants.AmenityLockablePedestal,
                OrganizationTagType.AmenityWhiteboardAtDesk => OrganizationTagTypeConstants.AmenityWhiteboardAtDesk,
                OrganizationTagType.AmenityTaskLamp => OrganizationTagTypeConstants.AmenityTaskLamp,
                OrganizationTagType.AmenityWhiteboard => OrganizationTagTypeConstants.AmenityWhiteboard,
                OrganizationTagType.AmenityGlassBoard => OrganizationTagTypeConstants.AmenityGlassBoard,
                OrganizationTagType.AmenityFlipChart => OrganizationTagTypeConstants.AmenityFlipChart,
                OrganizationTagType.AmenityMarkersIncluded => OrganizationTagTypeConstants.AmenityMarkersIncluded,
                OrganizationTagType.AmenityProjector => OrganizationTagTypeConstants.AmenityProjector,
                OrganizationTagType.AmenityLargeDisplay => OrganizationTagTypeConstants.AmenityLargeDisplay,
                OrganizationTagType.AmenityHdmiUsbCCasting => OrganizationTagTypeConstants.AmenityHdmiUsbCCasting,
                OrganizationTagType.AmenityVideoConferencingKit => OrganizationTagTypeConstants.AmenityVideoConferencingKit,
                OrganizationTagType.AmenitySpeakerphone => OrganizationTagTypeConstants.AmenitySpeakerphone,
                OrganizationTagType.AmenityRoomCamera => OrganizationTagTypeConstants.AmenityRoomCamera,
                OrganizationTagType.AmenityConferenceTable => OrganizationTagTypeConstants.AmenityConferenceTable,
                OrganizationTagType.AmenityBreakoutArea => OrganizationTagTypeConstants.AmenityBreakoutArea,
                OrganizationTagType.AmenityAcousticTreatment => OrganizationTagTypeConstants.AmenityAcousticTreatment,
                OrganizationTagType.AmenitySoundproofRoom => OrganizationTagTypeConstants.AmenitySoundproofRoom,
                OrganizationTagType.AmenityPhoneBooth => OrganizationTagTypeConstants.AmenityPhoneBooth,
                OrganizationTagType.AmenityQuietZone => OrganizationTagTypeConstants.AmenityQuietZone,
                OrganizationTagType.AmenityFocusRoom => OrganizationTagTypeConstants.AmenityFocusRoom,
                OrganizationTagType.AmenityConfidentialMeetingRoom => OrganizationTagTypeConstants.AmenityConfidentialMeetingRoom,
                OrganizationTagType.AmenityNoiseCancellingPanels => OrganizationTagTypeConstants.AmenityNoiseCancellingPanels,
                OrganizationTagType.AmenityAirConditioning => OrganizationTagTypeConstants.AmenityAirConditioning,
                OrganizationTagType.AmenityHeating => OrganizationTagTypeConstants.AmenityHeating,
                OrganizationTagType.AmenityFreshAirVentilation => OrganizationTagTypeConstants.AmenityFreshAirVentilation,
                OrganizationTagType.AmenityOperableWindows => OrganizationTagTypeConstants.AmenityOperableWindows,
                OrganizationTagType.AmenityNaturalLight => OrganizationTagTypeConstants.AmenityNaturalLight,
                OrganizationTagType.AmenityBlackoutBlinds => OrganizationTagTypeConstants.AmenityBlackoutBlinds,
                OrganizationTagType.AmenityAmbientLightingControls => OrganizationTagTypeConstants.AmenityAmbientLightingControls,
                OrganizationTagType.AmenityTemperatureControls => OrganizationTagTypeConstants.AmenityTemperatureControls,
                OrganizationTagType.AmenityAirPurifier => OrganizationTagTypeConstants.AmenityAirPurifier,
                OrganizationTagType.AmenityHumidityControl => OrganizationTagTypeConstants.AmenityHumidityControl,
                OrganizationTagType.AmenityCoffeeMachine => OrganizationTagTypeConstants.AmenityCoffeeMachine,
                OrganizationTagType.AmenityTeaStation => OrganizationTagTypeConstants.AmenityTeaStation,
                OrganizationTagType.AmenityFilteredWater => OrganizationTagTypeConstants.AmenityFilteredWater,
                OrganizationTagType.AmenitySparklingWater => OrganizationTagTypeConstants.AmenitySparklingWater,
                OrganizationTagType.AmenitySnackBar => OrganizationTagTypeConstants.AmenitySnackBar,
                OrganizationTagType.AmenityKitchenette => OrganizationTagTypeConstants.AmenityKitchenette,
                OrganizationTagType.AmenityFullKitchen => OrganizationTagTypeConstants.AmenityFullKitchen,
                OrganizationTagType.AmenityRefrigerator => OrganizationTagTypeConstants.AmenityRefrigerator,
                OrganizationTagType.AmenityMicrowave => OrganizationTagTypeConstants.AmenityMicrowave,
                OrganizationTagType.AmenityDishwasher => OrganizationTagTypeConstants.AmenityDishwasher,
                OrganizationTagType.AmenityCateringSupport => OrganizationTagTypeConstants.AmenityCateringSupport,
                OrganizationTagType.AmenityWheelchairAccessibleEntrance => OrganizationTagTypeConstants.AmenityWheelchairAccessibleEntrance,
                OrganizationTagType.AmenityElevatorAccess => OrganizationTagTypeConstants.AmenityElevatorAccess,
                OrganizationTagType.AmenityAccessibleRestroom => OrganizationTagTypeConstants.AmenityAccessibleRestroom,
                OrganizationTagType.AmenityAccessibleDeskHeight => OrganizationTagTypeConstants.AmenityAccessibleDeskHeight,
                OrganizationTagType.AmenityBrailleSignage => OrganizationTagTypeConstants.AmenityBrailleSignage,
                OrganizationTagType.AmenityHearingLoop => OrganizationTagTypeConstants.AmenityHearingLoop,
                OrganizationTagType.AmenityStepFreePath => OrganizationTagTypeConstants.AmenityStepFreePath,
                OrganizationTagType.AmenityWideDoorways => OrganizationTagTypeConstants.AmenityWideDoorways,
                OrganizationTagType.AmenityGenderNeutralRestroom => OrganizationTagTypeConstants.AmenityGenderNeutralRestroom,
                OrganizationTagType.AmenityPrayerRoom => OrganizationTagTypeConstants.AmenityPrayerRoom,
                OrganizationTagType.AmenityAccess247 => OrganizationTagTypeConstants.AmenityAccess247,
                OrganizationTagType.AmenityBusinessHoursAccess => OrganizationTagTypeConstants.AmenityBusinessHoursAccess,
                OrganizationTagType.AmenityKeycardEntry => OrganizationTagTypeConstants.AmenityKeycardEntry,
                OrganizationTagType.AmenityBiometricEntry => OrganizationTagTypeConstants.AmenityBiometricEntry,
                OrganizationTagType.AmenityReceptionDesk => OrganizationTagTypeConstants.AmenityReceptionDesk,
                OrganizationTagType.AmenityVisitorManagement => OrganizationTagTypeConstants.AmenityVisitorManagement,
                OrganizationTagType.AmenityCctv => OrganizationTagTypeConstants.AmenityCctv,
                OrganizationTagType.AmenityOnSiteSecurity => OrganizationTagTypeConstants.AmenityOnSiteSecurity,
                OrganizationTagType.AmenityLockableRoom => OrganizationTagTypeConstants.AmenityLockableRoom,
                OrganizationTagType.AmenityLockerStorage => OrganizationTagTypeConstants.AmenityLockerStorage,
                OrganizationTagType.AmenityAlarmSystem => OrganizationTagTypeConstants.AmenityAlarmSystem,
                OrganizationTagType.AmenityRestroomsNearby => OrganizationTagTypeConstants.AmenityRestroomsNearby,
                OrganizationTagType.AmenityShowerFacilities => OrganizationTagTypeConstants.AmenityShowerFacilities,
                OrganizationTagType.AmenityEndOfTripFacilities => OrganizationTagTypeConstants.AmenityEndOfTripFacilities,
                OrganizationTagType.AmenityBikeStorage => OrganizationTagTypeConstants.AmenityBikeStorage,
                OrganizationTagType.AmenityLoadingDockAccess => OrganizationTagTypeConstants.AmenityLoadingDockAccess,
                OrganizationTagType.AmenityFreightElevator => OrganizationTagTypeConstants.AmenityFreightElevator,
                OrganizationTagType.AmenityMailHandling => OrganizationTagTypeConstants.AmenityMailHandling,
                OrganizationTagType.AmenityPackageReceiving => OrganizationTagTypeConstants.AmenityPackageReceiving,
                OrganizationTagType.AmenityStorageRoom => OrganizationTagTypeConstants.AmenityStorageRoom,
                OrganizationTagType.AmenityWasteRecyclingStation => OrganizationTagTypeConstants.AmenityWasteRecyclingStation,
                OrganizationTagType.AmenityOnSiteParking => OrganizationTagTypeConstants.AmenityOnSiteParking,
                OrganizationTagType.AmenityReservedParking => OrganizationTagTypeConstants.AmenityReservedParking,
                OrganizationTagType.AmenityEvCharging => OrganizationTagTypeConstants.AmenityEvCharging,
                OrganizationTagType.AmenityStreetParkingNearby => OrganizationTagTypeConstants.AmenityStreetParkingNearby,
                OrganizationTagType.AmenityPublicTransitNearby => OrganizationTagTypeConstants.AmenityPublicTransitNearby,
                OrganizationTagType.AmenityTaxiRideshareZone => OrganizationTagTypeConstants.AmenityTaxiRideshareZone,
                OrganizationTagType.AmenityBicycleFriendlyAccess => OrganizationTagTypeConstants.AmenityBicycleFriendlyAccess,
                OrganizationTagType.AmenityGymAccess => OrganizationTagTypeConstants.AmenityGymAccess,
                OrganizationTagType.AmenityWellnessRoom => OrganizationTagTypeConstants.AmenityWellnessRoom,
                OrganizationTagType.AmenityNapPodRoom => OrganizationTagTypeConstants.AmenityNapPodRoom,
                OrganizationTagType.AmenityOutdoorTerrace => OrganizationTagTypeConstants.AmenityOutdoorTerrace,
                OrganizationTagType.AmenityGardenPatio => OrganizationTagTypeConstants.AmenityGardenPatio,
                OrganizationTagType.AmenityGameLoungeArea => OrganizationTagTypeConstants.AmenityGameLoungeArea,
                OrganizationTagType.AmenityStandingMeetingZone => OrganizationTagTypeConstants.AmenityStandingMeetingZone,
                OrganizationTagType.AmenityMeditationRoom => OrganizationTagTypeConstants.AmenityMeditationRoom,
                OrganizationTagType.AmenityChildcareNearby => OrganizationTagTypeConstants.AmenityChildcareNearby,
                OrganizationTagType.AmenityFamilyRoom => OrganizationTagTypeConstants.AmenityFamilyRoom,
                OrganizationTagType.AmenityLactationRoom => OrganizationTagTypeConstants.AmenityLactationRoom,
                OrganizationTagType.AmenityPetFriendly => OrganizationTagTypeConstants.AmenityPetFriendly,
                OrganizationTagType.AmenityServiceAnimalReady => OrganizationTagTypeConstants.AmenityServiceAnimalReady,
                OrganizationTagType.AmenityItSupportOnSite => OrganizationTagTypeConstants.AmenityItSupportOnSite,
                OrganizationTagType.AmenityFrontDeskSupport => OrganizationTagTypeConstants.AmenityFrontDeskSupport,
                OrganizationTagType.AmenityCommunityManager => OrganizationTagTypeConstants.AmenityCommunityManager,
                OrganizationTagType.AmenityCleaningService => OrganizationTagTypeConstants.AmenityCleaningService,
                OrganizationTagType.AmenityAfterHoursSupport => OrganizationTagTypeConstants.AmenityAfterHoursSupport,
                OrganizationTagType.AmenityFacilitiesHelpdesk => OrganizationTagTypeConstants.AmenityFacilitiesHelpdesk,
                OrganizationTagType.AmenityOnDemandSetup => OrganizationTagTypeConstants.AmenityOnDemandSetup,
                OrganizationTagType.AmenityHourlyBookable => OrganizationTagTypeConstants.AmenityHourlyBookable,
                OrganizationTagType.AmenityDailyPass => OrganizationTagTypeConstants.AmenityDailyPass,
                OrganizationTagType.AmenityMonthlyMembership => OrganizationTagTypeConstants.AmenityMonthlyMembership,
                OrganizationTagType.AmenityMinimumBookingDuration => OrganizationTagTypeConstants.AmenityMinimumBookingDuration,
                OrganizationTagType.AmenityMaxCapacity => OrganizationTagTypeConstants.AmenityMaxCapacity,
                OrganizationTagType.AmenityCancellationFlexibility => OrganizationTagTypeConstants.AmenityCancellationFlexibility,
                OrganizationTagType.AmenityRefundableBooking => OrganizationTagTypeConstants.AmenityRefundableBooking,
                OrganizationTagType.AmenityDepositRequired => OrganizationTagTypeConstants.AmenityDepositRequired,
                OrganizationTagType.AmenityLeadTimeRequirement => OrganizationTagTypeConstants.AmenityLeadTimeRequirement,
                OrganizationTagType.AmenityCheckInRequired => OrganizationTagTypeConstants.AmenityCheckInRequired,
                OrganizationTagType.AmenityHostApprovalRequired => OrganizationTagTypeConstants.AmenityHostApprovalRequired,
                OrganizationTagType.AmenityDeskPhone => OrganizationTagTypeConstants.AmenityDeskPhone,
                OrganizationTagType.AmenityKeyboardMouseIncluded => OrganizationTagTypeConstants.AmenityKeyboardMouseIncluded,
                OrganizationTagType.AmenityMonitorArm => OrganizationTagTypeConstants.AmenityMonitorArm,
                OrganizationTagType.AmenityBoardroomLayout => OrganizationTagTypeConstants.AmenityBoardroomLayout,
                OrganizationTagType.AmenityClassroomLayout => OrganizationTagTypeConstants.AmenityClassroomLayout,
                OrganizationTagType.AmenityHybridReady => OrganizationTagTypeConstants.AmenityHybridReady,
                OrganizationTagType.AmenityRecordingEnabled => OrganizationTagTypeConstants.AmenityRecordingEnabled,
                OrganizationTagType.AmenityStage => OrganizationTagTypeConstants.AmenityStage,
                OrganizationTagType.AmenityPaSystem => OrganizationTagTypeConstants.AmenityPaSystem,
                OrganizationTagType.AmenityLightingRig => OrganizationTagTypeConstants.AmenityLightingRig,
                OrganizationTagType.AmenityMovableSeating => OrganizationTagTypeConstants.AmenityMovableSeating,
                OrganizationTagType.AmenityEventStaffSupport => OrganizationTagTypeConstants.AmenityEventStaffSupport,
                OrganizationTagType.AmenitySoundBooth => OrganizationTagTypeConstants.AmenitySoundBooth,
                OrganizationTagType.AmenityGreenScreen => OrganizationTagTypeConstants.AmenityGreenScreen,
                OrganizationTagType.AmenitySpecializedToolsEquipment => OrganizationTagTypeConstants.AmenitySpecializedToolsEquipment,
                OrganizationTagType.AmenitySafetyComplianceKit => OrganizationTagTypeConstants.AmenitySafetyComplianceKit,

                _ => throw new ArgumentOutOfRangeException(null,
                    "Unexpected value encountered. Update enum mapping or caller input to include this case."),
            };

        public string ToOrganizationTagTypeName() =>
            src switch
            {
                OrganizationTagType.Custom => "Custom",
                OrganizationTagType.Zone => "Zone",
                OrganizationTagType.Product => "Product",

                OrganizationTagType.ResourceDesk => "Desk",
                OrganizationTagType.ResourceRoom => "Room",
                OrganizationTagType.ResourceParking => "Parking",
                OrganizationTagType.ResourceOthers => "Others",
                OrganizationTagType.ResourceEntireLocation => "Entire Location",

                OrganizationTagType.LocationSpaceTypeCarParkSpace => "Car Park Space",
                OrganizationTagType.LocationSpaceTypeEventSpace => "Event Space",
                OrganizationTagType.LocationSpaceTypeMeetingSpace => "Meeting Space",
                OrganizationTagType.LocationSpaceTypeOfficeSpace => "Office Space",
                OrganizationTagType.LocationSpaceTypeRetailSpace => "Retail Space",
                OrganizationTagType.LocationSpaceTypeStorageSpace => "Storage Space",
                OrganizationTagType.LocationSpaceTypeStudioSpace => "Studio Space",
                OrganizationTagType.LocationSpaceTypeCommercialKitchen => "Commercial Kitchen",
                OrganizationTagType.LocationSpaceTypeShootLocation => "Shoot Location",
                OrganizationTagType.LocationSpaceTypeOthers => "Others",

                OrganizationTagType.AmenityHighSpeedWifi => "High Speed WiFi",
                OrganizationTagType.AmenityDedicatedVlan => "Dedicated VLAN",
                OrganizationTagType.AmenityWiredEthernet => "Wired Ethernet",
                OrganizationTagType.AmenityGuestNetwork => "Guest Network",
                OrganizationTagType.AmenityVpnSupport => "VPN Support",
                OrganizationTagType.AmenityBackupInternet => "Backup Internet",
                OrganizationTagType.AmenityNetworkPrinting => "Network Printing",
                OrganizationTagType.AmenitySecureSsid => "Secure SSID",
                OrganizationTagType.AmenityPublicIpOption => "Public IP Option",
                OrganizationTagType.AmenityStandardPowerOutlets => "Standard Power Outlets",
                OrganizationTagType.AmenityUsbAPorts => "USB-A Ports",
                OrganizationTagType.AmenityUsbCPorts => "USB-C Ports",
                OrganizationTagType.AmenityWirelessCharging => "Wireless Charging",
                OrganizationTagType.AmenityPowerStrips => "Power Strips",
                OrganizationTagType.AmenityUpsBackedPower => "UPS Backed Power",
                OrganizationTagType.AmenityMonitorDockingStation => "Monitor Docking Station",
                OrganizationTagType.AmenityLaptopStandAvailability => "Laptop Stand Availability",
                OrganizationTagType.AmenityAdjustableDesk => "Adjustable Desk",
                OrganizationTagType.AmenityStandingDesk => "Standing Desk",
                OrganizationTagType.AmenityFixedDesk => "Fixed Desk",
                OrganizationTagType.AmenityErgonomicChair => "Ergonomic Chair",
                OrganizationTagType.AmenityExecutiveChair => "Executive Chair",
                OrganizationTagType.AmenityDualMonitorSetup => "Dual Monitor Setup",
                OrganizationTagType.AmenityPrivacyDeskDivider => "Privacy Desk Divider",
                OrganizationTagType.AmenityLockablePedestal => "Lockable Pedestal",
                OrganizationTagType.AmenityWhiteboardAtDesk => "Whiteboard at Desk",
                OrganizationTagType.AmenityTaskLamp => "Task Lamp",
                OrganizationTagType.AmenityWhiteboard => "Whiteboard",
                OrganizationTagType.AmenityGlassBoard => "Glass Board",
                OrganizationTagType.AmenityFlipChart => "Flip Chart",
                OrganizationTagType.AmenityMarkersIncluded => "Markers Included",
                OrganizationTagType.AmenityProjector => "Projector",
                OrganizationTagType.AmenityLargeDisplay => "Large Display",
                OrganizationTagType.AmenityHdmiUsbCCasting => "HDMI USB-C Casting",
                OrganizationTagType.AmenityVideoConferencingKit => "Video Conferencing Kit",
                OrganizationTagType.AmenitySpeakerphone => "Speakerphone",
                OrganizationTagType.AmenityRoomCamera => "Room Camera",
                OrganizationTagType.AmenityConferenceTable => "Conference Table",
                OrganizationTagType.AmenityBreakoutArea => "Breakout Area",
                OrganizationTagType.AmenityAcousticTreatment => "Acoustic Treatment",
                OrganizationTagType.AmenitySoundproofRoom => "Soundproof Room",
                OrganizationTagType.AmenityPhoneBooth => "Phone Booth",
                OrganizationTagType.AmenityQuietZone => "Quiet Zone",
                OrganizationTagType.AmenityFocusRoom => "Focus Room",
                OrganizationTagType.AmenityConfidentialMeetingRoom => "Confidential Meeting Room",
                OrganizationTagType.AmenityNoiseCancellingPanels => "Noise Cancelling Panels",
                OrganizationTagType.AmenityAirConditioning => "Air Conditioning",
                OrganizationTagType.AmenityHeating => "Heating",
                OrganizationTagType.AmenityFreshAirVentilation => "Fresh Air Ventilation",
                OrganizationTagType.AmenityOperableWindows => "Operable Windows",
                OrganizationTagType.AmenityNaturalLight => "Natural Light",
                OrganizationTagType.AmenityBlackoutBlinds => "Blackout Blinds",
                OrganizationTagType.AmenityAmbientLightingControls => "Ambient Lighting Controls",
                OrganizationTagType.AmenityTemperatureControls => "Temperature Controls",
                OrganizationTagType.AmenityAirPurifier => "Air Purifier",
                OrganizationTagType.AmenityHumidityControl => "Humidity Control",
                OrganizationTagType.AmenityCoffeeMachine => "Coffee Machine",
                OrganizationTagType.AmenityTeaStation => "Tea Station",
                OrganizationTagType.AmenityFilteredWater => "Filtered Water",
                OrganizationTagType.AmenitySparklingWater => "Sparkling Water",
                OrganizationTagType.AmenitySnackBar => "Snack Bar",
                OrganizationTagType.AmenityKitchenette => "Kitchenette",
                OrganizationTagType.AmenityFullKitchen => "Full Kitchen",
                OrganizationTagType.AmenityRefrigerator => "Refrigerator",
                OrganizationTagType.AmenityMicrowave => "Microwave",
                OrganizationTagType.AmenityDishwasher => "Dishwasher",
                OrganizationTagType.AmenityCateringSupport => "Catering Support",
                OrganizationTagType.AmenityWheelchairAccessibleEntrance => "Wheelchair Accessible Entrance",
                OrganizationTagType.AmenityElevatorAccess => "Elevator Access",
                OrganizationTagType.AmenityAccessibleRestroom => "Accessible Restroom",
                OrganizationTagType.AmenityAccessibleDeskHeight => "Accessible Desk Height",
                OrganizationTagType.AmenityBrailleSignage => "Braille Signage",
                OrganizationTagType.AmenityHearingLoop => "Hearing Loop",
                OrganizationTagType.AmenityStepFreePath => "Step Free Path",
                OrganizationTagType.AmenityWideDoorways => "Wide Doorways",
                OrganizationTagType.AmenityGenderNeutralRestroom => "Gender Neutral Restroom",
                OrganizationTagType.AmenityPrayerRoom => "Prayer Room",
                OrganizationTagType.AmenityAccess247 => "24/7 Access",
                OrganizationTagType.AmenityBusinessHoursAccess => "Business Hours Access",
                OrganizationTagType.AmenityKeycardEntry => "Keycard Entry",
                OrganizationTagType.AmenityBiometricEntry => "Biometric Entry",
                OrganizationTagType.AmenityReceptionDesk => "Reception Desk",
                OrganizationTagType.AmenityVisitorManagement => "Visitor Management",
                OrganizationTagType.AmenityCctv => "CCTV",
                OrganizationTagType.AmenityOnSiteSecurity => "On Site Security",
                OrganizationTagType.AmenityLockableRoom => "Lockable Room",
                OrganizationTagType.AmenityLockerStorage => "Locker Storage",
                OrganizationTagType.AmenityAlarmSystem => "Alarm System",
                OrganizationTagType.AmenityRestroomsNearby => "Restrooms Nearby",
                OrganizationTagType.AmenityShowerFacilities => "Shower Facilities",
                OrganizationTagType.AmenityEndOfTripFacilities => "End of Trip Facilities",
                OrganizationTagType.AmenityBikeStorage => "Bike Storage",
                OrganizationTagType.AmenityLoadingDockAccess => "Loading Dock Access",
                OrganizationTagType.AmenityFreightElevator => "Freight Elevator",
                OrganizationTagType.AmenityMailHandling => "Mail Handling",
                OrganizationTagType.AmenityPackageReceiving => "Package Receiving",
                OrganizationTagType.AmenityStorageRoom => "Storage Room",
                OrganizationTagType.AmenityWasteRecyclingStation => "Waste Recycling Station",
                OrganizationTagType.AmenityOnSiteParking => "On Site Parking",
                OrganizationTagType.AmenityReservedParking => "Reserved Parking",
                OrganizationTagType.AmenityEvCharging => "EV Charging",
                OrganizationTagType.AmenityStreetParkingNearby => "Street Parking Nearby",
                OrganizationTagType.AmenityPublicTransitNearby => "Public Transit Nearby",
                OrganizationTagType.AmenityTaxiRideshareZone => "Taxi Rideshare Zone",
                OrganizationTagType.AmenityBicycleFriendlyAccess => "Bicycle Friendly Access",
                OrganizationTagType.AmenityGymAccess => "Gym Access",
                OrganizationTagType.AmenityWellnessRoom => "Wellness Room",
                OrganizationTagType.AmenityNapPodRoom => "Nap Pod Room",
                OrganizationTagType.AmenityOutdoorTerrace => "Outdoor Terrace",
                OrganizationTagType.AmenityGardenPatio => "Garden Patio",
                OrganizationTagType.AmenityGameLoungeArea => "Game Lounge Area",
                OrganizationTagType.AmenityStandingMeetingZone => "Standing Meeting Zone",
                OrganizationTagType.AmenityMeditationRoom => "Meditation Room",
                OrganizationTagType.AmenityChildcareNearby => "Childcare Nearby",
                OrganizationTagType.AmenityFamilyRoom => "Family Room",
                OrganizationTagType.AmenityLactationRoom => "Lactation Room",
                OrganizationTagType.AmenityPetFriendly => "Pet Friendly",
                OrganizationTagType.AmenityServiceAnimalReady => "Service Animal Ready",
                OrganizationTagType.AmenityItSupportOnSite => "IT Support On Site",
                OrganizationTagType.AmenityFrontDeskSupport => "Front Desk Support",
                OrganizationTagType.AmenityCommunityManager => "Community Manager",
                OrganizationTagType.AmenityCleaningService => "Cleaning Service",
                OrganizationTagType.AmenityAfterHoursSupport => "After Hours Support",
                OrganizationTagType.AmenityFacilitiesHelpdesk => "Facilities Helpdesk",
                OrganizationTagType.AmenityOnDemandSetup => "On Demand Setup",
                OrganizationTagType.AmenityHourlyBookable => "Hourly Bookable",
                OrganizationTagType.AmenityDailyPass => "Daily Pass",
                OrganizationTagType.AmenityMonthlyMembership => "Monthly Membership",
                OrganizationTagType.AmenityMinimumBookingDuration => "Minimum Booking Duration",
                OrganizationTagType.AmenityMaxCapacity => "Max Capacity",
                OrganizationTagType.AmenityCancellationFlexibility => "Cancellation Flexibility",
                OrganizationTagType.AmenityRefundableBooking => "Refundable Booking",
                OrganizationTagType.AmenityDepositRequired => "Deposit Required",
                OrganizationTagType.AmenityLeadTimeRequirement => "Lead Time Requirement",
                OrganizationTagType.AmenityCheckInRequired => "Check In Required",
                OrganizationTagType.AmenityHostApprovalRequired => "Host Approval Required",
                OrganizationTagType.AmenityDeskPhone => "Desk Phone",
                OrganizationTagType.AmenityKeyboardMouseIncluded => "Keyboard Mouse Included",
                OrganizationTagType.AmenityMonitorArm => "Monitor Arm",
                OrganizationTagType.AmenityBoardroomLayout => "Boardroom Layout",
                OrganizationTagType.AmenityClassroomLayout => "Classroom Layout",
                OrganizationTagType.AmenityHybridReady => "Hybrid Ready",
                OrganizationTagType.AmenityRecordingEnabled => "Recording Enabled",
                OrganizationTagType.AmenityStage => "Stage",
                OrganizationTagType.AmenityPaSystem => "PA System",
                OrganizationTagType.AmenityLightingRig => "Lighting Rig",
                OrganizationTagType.AmenityMovableSeating => "Movable Seating",
                OrganizationTagType.AmenityEventStaffSupport => "Event Staff Support",
                OrganizationTagType.AmenitySoundBooth => "Sound Booth",
                OrganizationTagType.AmenityGreenScreen => "Green Screen",
                OrganizationTagType.AmenitySpecializedToolsEquipment => "Specialized Tools Equipment",
                OrganizationTagType.AmenitySafetyComplianceKit => "Safety Compliance Kit",

                _ => throw new ArgumentOutOfRangeException(null,
                    "Unexpected value encountered. Update enum mapping or caller input to include this case."),
            };
    }

    extension(OrganizationTagType? src)
    {
        public string ToNullableOrganizationTagType() =>
            src is null
                ? string.Empty
                : src.Value.ToOrganizationTagType();
    }
}
