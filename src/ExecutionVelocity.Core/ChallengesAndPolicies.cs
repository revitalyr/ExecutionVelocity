using System.Collections.Generic;

namespace ExecutionVelocity.Core;

public class CommonChallenges
{
    public static List<string> ListingQualityIssues = new()
    {
        "Missing or incomplete product information",
        "Poor quality images",
        "Inconsistent product descriptions",
        "Missing key product features",
        "Incorrect categorization"
    };

    public static List<string> ComplianceIssues = new()
    {
        "Trademark violations",
        "Copyright infringement",
        "Restricted product categories",
        "Prohibited content",
        "Misleading claims"
    };

    public static List<string> PerformanceIssues = new()
    {
        "Low conversion rates",
        "High return rates",
        "Poor customer reviews",
        "Low click-through rates",
        "High advertising costs"
    };

    public static List<string> InventoryIssues = new()
    {
        "Stockouts",
        "Overstocking",
        "Long fulfillment times",
        "Inaccurate inventory counts",
        "Seasonal demand fluctuations"
    };
}

public class AmazonPolicies
{
    public static List<string> RestrictedCategories = new()
    {
        "Alcohol",
        "Animals & Animal Products",
        "Automotive & Powersports",
        "Beauty",
        "Collectible Coins",
        "Digital Media Devices",
        "Electronics",
        "Fine Art",
        "Food & Beverage",
        "Gift Cards",
        "Health & Personal Care",
        "Home & Garden",
        "Jewelry",
        "Medical Devices",
        "Music",
        "Musical Instruments",
        "Office Products",
        "Outdoors",
        "Personal Safety",
        "Software & Computer Games",
        "Sports",
        "Tools & Home Improvement",
        "Toys & Games",
        "Video, DVD, & Blu-ray"
    };

    public static List<string> ProhibitedItems = new()
    {
        "Alcoholic beverages",
        "Animals and animal-related products",
        "Art - fakes, copies, or replicas",
        "Currency, coins, cash equivalents, and gift cards",
        "Electronics equipment and devices",
        "Embargoed countries products",
        "Event tickets",
        "Firearms, weapons, and related items",
        "Gambling related items",
        "Government documents, identification, and licenses",
        "Hazardous materials",
        "Human parts and remains",
        "Illegal items",
        "Lock-picking devices",
        "Lottery tickets",
        "Mailing lists and personal information",
        "Medical and healthcare items",
        "Multi-level marketing and pyramid schemes",
        "Offensive and controversial items",
        "Plants and seeds",
        "Police-related items",
        "Prescription drugs and medical devices",
        "Recalled items",
        "Slot machines",
        "Stolen property",
        "Surveillance equipment",
        "Tobacco and related products",
        "Used cosmetics",
        "Weapons and related items"
    };

    public static List<string> ComplianceRequirements = new()
    {
        "Product safety compliance",
        "Labeling requirements",
        "Packaging requirements",
        "Documentation requirements",
        "Testing requirements"
    };
}

public class ASINManagementPolicies
{
    public static int MaxASINsPerCluster = 50;
    public static int MinImagesPerASIN = 3;
    public static int MaxKeywordsPerASIN = 50;
    public static decimal MinimumConversionRate = 0.02m;
    public static decimal MinimumClickThroughRate = 0.01m;
    public static int MaximumPriceChangePercentage = 20;
    public static int MinimumInventoryDays = 30;
    public static int MaximumFulfillmentTimeDays = 2;
}