using System.Collections.Generic;
using System.Linq;

namespace visland.Workshop;

/// <summary>
/// Stable Overseas Casuals item names keyed by MJICraftworksObject row ID.
/// The IDs are language-independent, so this map also works when the client
/// does not ship the English Item sheet (for example, the Traditional Chinese client).
/// </summary>
internal static class WorkshopItemNames
{
    private static readonly IReadOnlyDictionary<uint, string> OCBotNames = new Dictionary<uint, string>
    {
        [1] = "Potion",
        [2] = "Firesand",
        [3] = "Wooden Chair",
        [4] = "Grilled Clam",
        [5] = "Necklace",
        [6] = "Coral Ring",
        [7] = "Barbut",
        [8] = "Macuahuitl",
        [9] = "Sauerkraut",
        [10] = "Baked Pumpkin",
        [11] = "Tunic",
        [12] = "Culinary Knife",
        [13] = "Brush",
        [14] = "Boiled Egg",
        [15] = "Hora",
        [16] = "Earrings",
        [17] = "Butter",
        [18] = "Brick Counter",
        [19] = "Bronze Sheep",
        [20] = "Growth Formula",
        [21] = "Garnet Rapier",
        [22] = "Spruce Round Shield",
        [23] = "Shark Oil",
        [24] = "Silver Ear Cuffs",
        [25] = "Sweet Popoto",
        [26] = "Parsnip Salad",
        [27] = "Caramels",
        [28] = "Ribbon",
        [29] = "Rope",
        [30] = "Cavalier's Hat",
        [31] = "Horn",
        [32] = "Salt Cod",
        [33] = "Squid Ink",
        [34] = "Essential Draught",
        [35] = "Isleberry Jam",
        [36] = "Tomato Relish",
        [37] = "Onion Soup",
        [38] = "Pie",
        [39] = "Corn Flakes",
        [40] = "Pickled Radish",
        [41] = "Iron Axe",
        [42] = "Quartz Ring",
        [43] = "Porcelain Vase",
        [44] = "Vegetable Juice",
        [45] = "Pumpkin Pudding",
        [46] = "Sheepfluff Rug",
        [47] = "Garden Scythe",
        [48] = "Bed",
        [49] = "Scale Fingers",
        [50] = "Crook",
        [51] = "Coral Sword",
        [52] = "Coconut Juice",
        [53] = "Honey",
        [54] = "Seashine Opal",
        [55] = "Dried Flowers",
        [56] = "Powdered Paprika",
        [57] = "Cawl Cennin",
        [58] = "Isloaf",
        [59] = "Popoto Salad",
        [60] = "Dressing",
        [61] = "Stove",
        [62] = "Lantern",
        [63] = "Natron",
        [64] = "Bouillabaisse",
        [65] = "Fossil Display",
        [66] = "Bathtub",
        [67] = "Spectacles",
        [68] = "Cooling Glass",
        [69] = "Runner Bean Saute",
        [70] = "Beet Soup",
        [71] = "Imam Bayildi",
        [72] = "Pickled Zucchini",
        [73] = "Brass Serving Dish",
        [74] = "Grinding Wheel",
        [75] = "Durium Tathlums",
        [76] = "Gold Hairpin",
        [77] = "Mammet Award",
        [78] = "Fruit Punch",
        [79] = "Sweet Popoto Pie",
        [80] = "Peperoncino",
        [81] = "Buffalo Bean Salad",
    };

    public static string BotName(uint craftObjectId) => OCBotNames.GetValueOrDefault(craftObjectId, "");

    public static List<string> BuildBotNameIndex(IEnumerable<uint> craftObjectIds)
    {
        var ids = craftObjectIds.Distinct().ToList();
        var result = Enumerable.Repeat("", checked((int)ids.DefaultIfEmpty(0u).Max() + 1)).ToList();
        foreach (var id in ids)
            result[checked((int)id)] = BotName(id);
        return result;
    }
}
