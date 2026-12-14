namespace Halcyon.Domain.Addressing;

/// <summary>What is said in each part of the day, in the order of <see cref="DayParts.Names"/>, in the languages that have their own day-part greetings.</summary>
internal static class DayPartPhrases
{
    /// <summary>The four greetings of each language: morning, afternoon, evening, night.</summary>
    public static LocalizedPhrases Table { get; } = new(4, new Dictionary<string, string[]>
    {
        ["spanish"] = ["Buenos d\u00edas", "Buenas tardes", "Buenas tardes", "Buenas noches"],
        ["french"] = ["Bonjour", "Bonjour", "Bonsoir", "Bonne nuit"],
        ["german"] = ["Guten Morgen", "Guten Tag", "Guten Abend", "Gute Nacht"],
        ["italian"] = ["Buongiorno", "Buon pomeriggio", "Buonasera", "Buonanotte"],
        ["portuguese"] = ["Bom dia", "Boa tarde", "Boa noite", "Boa noite"],
        ["dutch"] = ["Goedemorgen", "Goedemiddag", "Goedenavond", "Goedenacht"],
        ["swedish"] = ["God morgon", "God eftermiddag", "God kv\u00e4ll", "God natt"],
        ["norwegian"] = ["God morgen", "God ettermiddag", "God kveld", "God natt"],
        ["finnish"] = ["Hyv\u00e4\u00e4 huomenta", "Hyv\u00e4\u00e4 p\u00e4iv\u00e4\u00e4", "Hyv\u00e4\u00e4 iltaa", "Hyv\u00e4\u00e4 y\u00f6t\u00e4"],
        ["czech"] = ["Dobr\u00e9 r\u00e1no", "Dobr\u00e9 odpoledne", "Dobr\u00fd ve\u010der", "Dobrou noc"],
        ["russian"] = ["\u0414\u043e\u0431\u0440\u043e\u0435 \u0443\u0442\u0440\u043e", "\u0414\u043e\u0431\u0440\u044b\u0439 \u0434\u0435\u043d\u044c", "\u0414\u043e\u0431\u0440\u044b\u0439 \u0432\u0435\u0447\u0435\u0440", "\u0421\u043f\u043e\u043a\u043e\u0439\u043d\u043e\u0439 \u043d\u043e\u0447\u0438"],
        ["indonesian"] = ["Selamat pagi", "Selamat siang", "Selamat sore", "Selamat malam"],
        ["hungarian"] = ["J\u00f3 reggelt", "J\u00f3 napot", "J\u00f3 est\u00e9t", "J\u00f3 \u00e9jszak\u00e1t"],
        ["danish"] = ["God morgen", "God eftermiddag", "God aften", "Godnat"],
        ["romanian"] = ["Bun\u0103 diminea\u021ba", "Bun\u0103 ziua", "Bun\u0103 seara", "Noapte bun\u0103"],
        ["icelandic"] = ["G\u00f3\u00f0an daginn", "G\u00f3\u00f0an daginn", "Gott kv\u00f6ld", "G\u00f3\u00f0a n\u00f3tt"],
        ["catalan"] = ["Bon dia", "Bona tarda", "Bon vespre", "Bona nit"],
        ["slovak"] = ["Dobr\u00e9 r\u00e1no", "Dobr\u00fd de\u0148", "Dobr\u00fd ve\u010der", "Dobr\u00fa noc"],
        ["bulgarian"] = ["\u0414\u043e\u0431\u0440\u043e \u0443\u0442\u0440\u043e", "\u0414\u043e\u0431\u044a\u0440 \u0434\u0435\u043d", "\u0414\u043e\u0431\u044a\u0440 \u0432\u0435\u0447\u0435\u0440", "\u041b\u0435\u043a\u0430 \u043d\u043e\u0449"],
        ["lithuanian"] = ["Labas rytas", "Laba diena", "Labas vakaras", "Labanakt"],
        ["estonian"] = ["Tere hommikust", "Tere p\u00e4evast", "Tere \u00f5htust", "Head \u00f6\u00f6d"],
        ["latvian"] = ["Labr\u012bt", "Labdien", "Labvakar", "Ar labu nakti"],
        ["croatian"] = ["Dobro jutro", "Dobar dan", "Dobra ve\u010der", "Laku no\u0107"],
        ["slovenian"] = ["Dobro jutro", "Dober dan", "Dober ve\u010der", "Lahko no\u010d"],
        ["serbian"] = ["Dobro jutro", "Dobar dan", "Dobro ve\u010de", "Laku no\u0107"],
        ["afrikaans"] = ["Goeie m\u00f4re", "Goeie middag", "Goeie aand", "Goeie nag"],
        ["welsh"] = ["Bore da", "Prynhawn da", "Noswaith dda", "Nos da"],
        ["basque"] = ["Egun on", "Eguerdi on", "Arratsalde on", "Gabon"],
        ["esperanto"] = ["Bonan matenon", "Bonan posttagmezon", "Bonan vesperon", "Bonan nokton"],
        ["uzbek"] = ["Xayrli tong", "Xayrli kun", "Xayrli kech", "Xayrli tun"],
        ["khmer"] = ["\u17a2\u179a\u17bb\u178e\u179f\u17bd\u179f\u17d2\u178f\u17b8", "\u1791\u17b7\u179c\u17b6\u179f\u17bd\u179f\u17d2\u178f\u17b8", "\u179f\u17b6\u1799\u178e\u17d2\u17a0\u179f\u17bd\u179f\u17d2\u178f\u17b8", "\u179a\u17b6\u178f\u17d2\u179a\u17b8\u179f\u17bd\u179f\u17d2\u178f\u17b8"],
        ["sinhala"] = ["\u0dc3\u0dd4\u0db7 \u0d8b\u0daf\u0dd1\u0dc3\u0db1\u0d9a\u0dca", "\u0dc3\u0dd4\u0db7 \u0daf\u0dc4\u0dc0\u0dbd\u0d9a\u0dca", "\u0dc3\u0dd4\u0db7 \u0dc3\u0dd0\u0db1\u0dca\u0daf\u0dd1\u0dc0\u0d9a\u0dca", "\u0dc3\u0dd4\u0db7 \u0dbb\u0dd0\u0dba\u0d9a\u0dca"],
        ["malayalam"] = ["\u0d36\u0d41\u0d2d \u0d2a\u0d4d\u0d30\u0d2d\u0d3e\u0d24\u0d02", "\u0d36\u0d41\u0d2d \u0d2e\u0d27\u0d4d\u0d2f\u0d3e\u0d39\u0d4d\u0d28\u0d02", "\u0d36\u0d41\u0d2d \u0d38\u0d3e\u0d2f\u0d3e\u0d39\u0d4d\u0d28\u0d02", "\u0d36\u0d41\u0d2d \u0d30\u0d3e\u0d24\u0d4d\u0d30\u0d3f"],
        ["punjabi"] = ["\u0a38\u0a3c\u0a41\u0a2d \u0a38\u0a35\u0a47\u0a30", "\u0a38\u0a3c\u0a41\u0a2d \u0a26\u0a41\u0a2a\u0a39\u0a3f\u0a30", "\u0a38\u0a3c\u0a41\u0a2d \u0a38\u0a3c\u0a3e\u0a2e", "\u0a38\u0a3c\u0a41\u0a2d \u0a30\u0a3e\u0a24"],
        ["gujarati"] = ["\u0ab8\u0ac1\u0aaa\u0acd\u0ab0\u0aad\u0abe\u0aa4", "\u0ab6\u0ac1\u0aad \u0aac\u0aaa\u0acb\u0ab0", "\u0ab6\u0ac1\u0aad \u0ab8\u0abe\u0a82\u0a9c", "\u0ab6\u0ac1\u0aad \u0ab0\u0abe\u0aa4\u0acd\u0ab0\u0abf"],
        ["kannada"] = ["\u0cb6\u0cc1\u0cad\u0ccb\u0ca6\u0caf", "\u0cb6\u0cc1\u0cad \u0cae\u0ca7\u0ccd\u0caf\u0cbe\u0cb9\u0ccd\u0ca8", "\u0cb6\u0cc1\u0cad \u0cb8\u0c82\u0c9c\u0cc6", "\u0cb6\u0cc1\u0cad \u0cb0\u0cbe\u0ca4\u0ccd\u0cb0\u0cbf"],
        ["marathi"] = ["\u0938\u0941\u092a\u094d\u0930\u092d\u093e\u0924", "\u0936\u0941\u092d \u0926\u0941\u092a\u093e\u0930", "\u0936\u0941\u092d \u0938\u0902\u0927\u094d\u092f\u093e\u0915\u093e\u0933", "\u0936\u0941\u092d \u0930\u093e\u0924\u094d\u0930\u0940"],
        ["telugu"] = ["\u0c36\u0c41\u0c2d\u0c4b\u0c26\u0c2f\u0c02", "\u0c36\u0c41\u0c2d \u0c2e\u0c27\u0c4d\u0c2f\u0c3e\u0c39\u0c4d\u0c28\u0c02", "\u0c36\u0c41\u0c2d \u0c38\u0c3e\u0c2f\u0c02\u0c24\u0c4d\u0c30\u0c02", "\u0c36\u0c41\u0c2d \u0c30\u0c3e\u0c24\u0c4d\u0c30\u0c3f"],
        ["malay"] = ["Selamat pagi", "Selamat tengah hari", "Selamat petang", "Selamat malam"],
        ["tagalog"] = ["Magandang umaga", "Magandang tanghali", "Magandang hapon", "Magandang gabi"],
        ["bengali"] = ["\u09b8\u09c1\u09aa\u09cd\u09b0\u09ad\u09be\u09a4", "\u09b6\u09c1\u09ad\u0020\u0985\u09aa\u09b0\u09be\u09b9\u09cd\u09a8", "\u09b6\u09c1\u09ad\u0020\u09b8\u09a8\u09cd\u09a7\u09cd\u09af\u09be", "\u09b6\u09c1\u09ad\u0020\u09b0\u09be\u09a4\u09cd\u09b0\u09bf"],
        ["kazakh"] = ["\u049a\u0430\u0439\u044b\u0440\u043b\u044b \u0442\u0430\u04a3", "\u049a\u0430\u0439\u044b\u0440\u043b\u044b \u043a\u04af\u043d", "\u049a\u0430\u0439\u044b\u0440\u043b\u044b \u043a\u0435\u0448", "\u049a\u0430\u0439\u044b\u0440\u043b\u044b \u0442\u04af\u043d"],
        ["georgian"] = ["\u10d3\u10d8\u10da\u10d0 \u10db\u10e8\u10d5\u10d8\u10d3\u10dd\u10d1\u10d8\u10e1\u10d0", "\u10d3\u10e6\u10d4 \u10db\u10e8\u10d5\u10d8\u10d3\u10dd\u10d1\u10d8\u10e1\u10d0", "\u10e1\u10d0\u10e6\u10d0\u10db\u10dd \u10db\u10e8\u10d5\u10d8\u10d3\u10dd\u10d1\u10d8\u10e1\u10d0", "\u10e6\u10d0\u10db\u10d4 \u10db\u10e8\u10d5\u10d8\u10d3\u10dd\u10d1\u10d8\u10e1\u10d0"],
        ["turkish"] = ["G\u00fcnayd\u0131n", "T\u00fcnayd\u0131n", "\u0130yi ak\u015famlar", "\u0130yi geceler"],
    });
}
