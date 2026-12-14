namespace Halcyon.Domain.Addressing;

/// <summary>What is said on each day of the week, Monday first, in the languages that have their own day greetings.</summary>
internal static class WeekdayPhrases
{
    /// <summary>The seven greetings of each language, Monday to Sunday.</summary>
    public static LocalizedPhrases Table { get; } = new(7, new Dictionary<string, string[]>
    {
        ["spanish"] = ["Feliz lunes", "Feliz martes", "Feliz mi\u00e9rcoles", "Feliz jueves", "Feliz viernes", "Feliz s\u00e1bado", "Feliz domingo"],
        ["french"] = ["Bon lundi", "Bon mardi", "Bon mercredi", "Bon jeudi", "Bon vendredi", "Bon samedi", "Bon dimanche"],
        ["german"] = ["Sch\u00f6nen Montag", "Sch\u00f6nen Dienstag", "Sch\u00f6nen Mittwoch", "Sch\u00f6nen Donnerstag", "Sch\u00f6nen Freitag", "Sch\u00f6nen Samstag", "Sch\u00f6nen Sonntag"],
        ["italian"] = ["Buon luned\u00ec", "Buon marted\u00ec", "Buon mercoled\u00ec", "Buon gioved\u00ec", "Buon venerd\u00ec", "Buon sabato", "Buona domenica"],
        ["portuguese"] = ["Boa segunda-feira", "Boa ter\u00e7a-feira", "Boa quarta-feira", "Boa quinta-feira", "Boa sexta-feira", "Bom s\u00e1bado", "Bom domingo"],
        ["dutch"] = ["Fijne maandag", "Fijne dinsdag", "Fijne woensdag", "Fijne donderdag", "Fijne vrijdag", "Fijne zaterdag", "Fijne zondag"],
        ["swedish"] = ["Trevlig m\u00e5ndag", "Trevlig tisdag", "Trevlig onsdag", "Trevlig torsdag", "Trevlig fredag", "Trevlig l\u00f6rdag", "Trevlig s\u00f6ndag"],
        ["danish"] = ["Dejlig mandag", "Dejlig tirsdag", "Dejlig onsdag", "Dejlig torsdag", "Dejlig fredag", "Dejlig l\u00f8rdag", "Dejlig s\u00f8ndag"],
        ["catalan"] = ["Bon dilluns", "Bon dimarts", "Bon dimecres", "Bon dijous", "Bon divendres", "Bon dissabte", "Bon diumenge"],
        ["slovak"] = ["Pekn\u00fd pondelok", "Pekn\u00fd utorok", "Pekn\u00e1 streda", "Pekn\u00fd \u0161tvrtok", "Pekn\u00fd piatok", "Pekn\u00e1 sobota", "Pekn\u00e1 nede\u013ea"],
        ["icelandic"] = ["G\u00f3\u00f0an m\u00e1nudag", "G\u00f3\u00f0an \u00feri\u00f0judag", "G\u00f3\u00f0an mi\u00f0vikudag", "G\u00f3\u00f0an fimmtudag", "G\u00f3\u00f0an f\u00f6studag", "G\u00f3\u00f0an laugardag", "G\u00f3\u00f0an sunnudag"],
        ["bulgarian"] = ["\u0425\u0443\u0431\u0430\u0432 \u043f\u043e\u043d\u0435\u0434\u0435\u043b\u043d\u0438\u043a", "\u0425\u0443\u0431\u0430\u0432 \u0432\u0442\u043e\u0440\u043d\u0438\u043a", "\u0425\u0443\u0431\u0430\u0432\u0430 \u0441\u0440\u044f\u0434\u0430", "\u0425\u0443\u0431\u0430\u0432 \u0447\u0435\u0442\u0432\u044a\u0440\u0442\u044a\u043a", "\u0425\u0443\u0431\u0430\u0432 \u043f\u0435\u0442\u044a\u043a", "\u0425\u0443\u0431\u0430\u0432\u0430 \u0441\u044a\u0431\u043e\u0442\u0430", "\u0425\u0443\u0431\u0430\u0432\u0430 \u043d\u0435\u0434\u0435\u043b\u044f"],
        ["croatian"] = ["Sretan ponedjeljak", "Sretan utorak", "Sretna srijeda", "Sretan \u010detvrtak", "Sretan petak", "Sretna subota", "Sretna nedjelja"],
        ["czech"] = ["Hezk\u00e9 pond\u011bl\u00ed", "Hezk\u00e9 \u00fater\u00fd", "Hezkou st\u0159edu", "Hezk\u00fd \u010dtvrtek", "Hezk\u00fd p\u00e1tek", "Hezkou sobotu", "Hezkou ned\u011bli"],
        ["norwegian"] = ["God mandag", "God tirsdag", "God onsdag", "God torsdag", "God fredag", "God l\u00f8rdag", "God s\u00f8ndag"],
        ["slovenian"] = ["Lep ponedeljek", "Lep torek", "Lepa sreda", "Lep \u010detrtek", "Lep petek", "Lepa sobota", "Lepa nedelja"],
        ["russian"] = ["\u0425\u043e\u0440\u043e\u0448\u0435\u0433\u043e \u043f\u043e\u043d\u0435\u0434\u0435\u043b\u044c\u043d\u0438\u043a\u0430", "\u0425\u043e\u0440\u043e\u0448\u0435\u0433\u043e \u0432\u0442\u043e\u0440\u043d\u0438\u043a\u0430", "\u0425\u043e\u0440\u043e\u0448\u0435\u0439 \u0441\u0440\u0435\u0434\u044b", "\u0425\u043e\u0440\u043e\u0448\u0435\u0433\u043e \u0447\u0435\u0442\u0432\u0435\u0440\u0433\u0430", "\u0425\u043e\u0440\u043e\u0448\u0435\u0439 \u043f\u044f\u0442\u043d\u0438\u0446\u044b", "\u0425\u043e\u0440\u043e\u0448\u0435\u0439 \u0441\u0443\u0431\u0431\u043e\u0442\u044b", "\u0425\u043e\u0440\u043e\u0448\u0435\u0433\u043e \u0432\u043e\u0441\u043a\u0440\u0435\u0441\u0435\u043d\u044c\u044f"],
        ["serbian"] = ["Sre\u0107an ponedeljak", "Sre\u0107an utorak", "Sre\u0107na sreda", "Sre\u0107an \u010detvrtak", "Sre\u0107an petak", "Sre\u0107na subota", "Sre\u0107na nedelja"],
        ["finnish"] = ["Hyv\u00e4\u00e4 maanantaita", "Hyv\u00e4\u00e4 tiistaita", "Hyv\u00e4\u00e4 keskiviikkoa", "Hyv\u00e4\u00e4 torstaita", "Hyv\u00e4\u00e4 perjantaita", "Hyv\u00e4\u00e4 lauantaita", "Hyv\u00e4\u00e4 sunnuntaita"],
        ["afrikaans"] = ["Lekker Maandag", "Lekker Dinsdag", "Lekker Woensdag", "Lekker Donderdag", "Lekker Vrydag", "Lekker Saterdag", "Lekker Sondag"],
        ["tagalog"] = ["Maligayang Lunes", "Maligayang Martes", "Maligayang Miyerkules", "Maligayang Huwebes", "Maligayang Biyernes", "Maligayang Sabado", "Maligayang Linggo"],
        ["galician"] = ["Feliz luns", "Feliz martes", "Feliz m\u00e9rcores", "Feliz xoves", "Feliz venres", "Feliz s\u00e1bado", "Feliz domingo"],
        ["persian"] = ["\u062f\u0648\u0634\u0646\u0628\u0647 \u0628\u062e\u06cc\u0631", "\u0633\u0647\u200c\u0634\u0646\u0628\u0647 \u0628\u062e\u06cc\u0631", "\u0686\u0647\u0627\u0631\u0634\u0646\u0628\u0647 \u0628\u062e\u06cc\u0631", "\u067e\u0646\u062c\u0634\u0646\u0628\u0647 \u0628\u062e\u06cc\u0631", "\u062c\u0645\u0639\u0647 \u0628\u062e\u06cc\u0631", "\u0634\u0646\u0628\u0647 \u0628\u062e\u06cc\u0631", "\u06cc\u06a9\u0634\u0646\u0628\u0647 \u0628\u062e\u06cc\u0631"],
        ["gujarati"] = ["\u0ab6\u0ac1\u0aad \u0ab8\u0acb\u0aae\u0ab5\u0abe\u0ab0", "\u0ab6\u0ac1\u0aad \u0aae\u0a82\u0a97\u0ab3\u0ab5\u0abe\u0ab0", "\u0ab6\u0ac1\u0aad \u0aac\u0ac1\u0aa7\u0ab5\u0abe\u0ab0", "\u0ab6\u0ac1\u0aad \u0a97\u0ac1\u0ab0\u0ac1\u0ab5\u0abe\u0ab0", "\u0ab6\u0ac1\u0aad \u0ab6\u0ac1\u0a95\u0acd\u0ab0\u0ab5\u0abe\u0ab0", "\u0ab6\u0ac1\u0aad \u0ab6\u0aa8\u0abf\u0ab5\u0abe\u0ab0", "\u0ab6\u0ac1\u0aad \u0ab0\u0ab5\u0abf\u0ab5\u0abe\u0ab0"],
        ["kannada"] = ["\u0cb6\u0cc1\u0cad \u0cb8\u0ccb\u0cae\u0cb5\u0cbe\u0cb0", "\u0cb6\u0cc1\u0cad \u0cae\u0c82\u0c97\u0cb3\u0cb5\u0cbe\u0cb0", "\u0cb6\u0cc1\u0cad \u0cac\u0cc1\u0ca7\u0cb5\u0cbe\u0cb0", "\u0cb6\u0cc1\u0cad \u0c97\u0cc1\u0cb0\u0cc1\u0cb5\u0cbe\u0cb0", "\u0cb6\u0cc1\u0cad \u0cb6\u0cc1\u0c95\u0ccd\u0cb0\u0cb5\u0cbe\u0cb0", "\u0cb6\u0cc1\u0cad \u0cb6\u0ca8\u0cbf\u0cb5\u0cbe\u0cb0", "\u0cb6\u0cc1\u0cad \u0cad\u0cbe\u0ca8\u0cc1\u0cb5\u0cbe\u0cb0"],
        ["marathi"] = ["\u0936\u0941\u092d \u0938\u094b\u092e\u0935\u093e\u0930", "\u0936\u0941\u092d \u092e\u0902\u0917\u0933\u0935\u093e\u0930", "\u0936\u0941\u092d \u092c\u0941\u0927\u0935\u093e\u0930", "\u0936\u0941\u092d \u0917\u0941\u0930\u0941\u0935\u093e\u0930", "\u0936\u0941\u092d \u0936\u0941\u0915\u094d\u0930\u0935\u093e\u0930", "\u0936\u0941\u092d \u0936\u0928\u093f\u0935\u093e\u0930", "\u0936\u0941\u092d \u0930\u0935\u093f\u0935\u093e\u0930"],
        ["telugu"] = ["\u0c36\u0c41\u0c2d \u0c38\u0c4b\u0c2e\u0c35\u0c3e\u0c30\u0c02", "\u0c36\u0c41\u0c2d \u0c2e\u0c02\u0c17\u0c33\u0c35\u0c3e\u0c30\u0c02", "\u0c36\u0c41\u0c2d \u0c2c\u0c41\u0c27\u0c35\u0c3e\u0c30\u0c02", "\u0c36\u0c41\u0c2d \u0c17\u0c41\u0c30\u0c41\u0c35\u0c3e\u0c30\u0c02", "\u0c36\u0c41\u0c2d \u0c36\u0c41\u0c15\u0c4d\u0c30\u0c35\u0c3e\u0c30\u0c02", "\u0c36\u0c41\u0c2d \u0c36\u0c28\u0c3f\u0c35\u0c3e\u0c30\u0c02", "\u0c36\u0c41\u0c2d \u0c06\u0c26\u0c3f\u0c35\u0c3e\u0c30\u0c02"],
        ["malay"] = ["Selamat hari Isnin", "Selamat hari Selasa", "Selamat hari Rabu", "Selamat hari Khamis", "Selamat hari Jumaat", "Selamat hari Sabtu", "Selamat hari Ahad"],
        ["esperanto"] = ["Bonan lundon", "Bonan mardon", "Bonan merkredon", "Bonan \u0135a\u016ddon", "Bonan vendredon", "Bonan sabaton", "Bonan diman\u0109on"],
        ["hungarian"] = ["Kellemes h\u00e9tf\u0151t", "Kellemes keddet", "Kellemes szerd\u00e1t", "Kellemes cs\u00fct\u00f6rt\u00f6k\u00f6t", "Kellemes p\u00e9ntek\u0065t", "Kellemes szombatot", "Kellemes vas\u00e1rnapot"],
    });
}
