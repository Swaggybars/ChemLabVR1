using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Hazard = ChemicalData.Hazard;
using Family = ChemicalData.Family;

public static class StorageGuide
{
    // Row and column order follows Hazard's bit indices, as in DepolamaMatrisi.jpg.
    static readonly string[] rows = {
        "+---!-!--", "-+--+-+--", "--+-!-!--", "---+-----", "!+!-+-++-",
        "-----+---", "!+!-+-++-", "----+-++-", "--------+"
    };

    public static char Intersection(Hazard a, Hazard b)
    {
        if (a == 0 || b == 0) return '?';
        char result = '+';
        for (int i=0; i<9; i++)
        for (int j=0; j<9; j++)
        {
            if (((int)a & (1<<i)) == 0 || ((int)b & (1<<j)) == 0) continue;
            if (rows[i][j] == '-') return '-';
            if (rows[i][j] == '!') result = '!';
        }
        return result;
    }

    public static string Describe(ChemicalData a, ChemicalData b)
    {
        bool Pair(Family x, Family y) =>
            a.storageFamily == x && b.storageFamily == y || a.storageFamily == y && b.storageFamily == x;
        if (Pair(Family.WaterReactive, Family.Water))
            return "AYRI DEPOLA • Su matriste bir tehlike sınıfı değil. Özel kural geçerli. Sodyum suyla tepkimeye girer ve yanıcı gaz açığa çıkarır.";
        string rule = Intersection(a.hazards,b.hazards) switch {
            '+' => "Matris (+) aynı alanı uygun gösteriyor.",
            '-' => "Matris (−) birlikte depolamayı yasaklıyor.",
            '!' => "Matris (!) ek önlem gerektiriyor.",
            _ => "Matris bu eşleşmeyi kapsamıyor."
        };
        if (Pair(Family.Peroxide, Family.ManganeseDioxide))
            return "AYRI DEPOLA • " + rule + " MnO₂, peroksitin ayrışmasını hızlandırır. Oksitleyici işareti açığa çıkan O₂ içindir.";
        if (Pair(Family.Acid, Family.Base))
            return "AYRI DEPOLA • " + rule + " Ancak asit ve baz temas ederse ısı açığa çıkar. Özel uyumsuzluk önceliklidir.";
        return rule + " Güvenlik bilgi formlarını kontrol etmeden birlikte depolama.";
    }
}

public sealed class SafetyBoard
{
    static readonly string[] names = { "Basınçlı gaz", "Korozif", "Yanıcı", "Çevreye zararlı",
        "Tahriş edici", "Oksitleyici", "Sağlık tehlikesi", "Zehirli", "Patlayıcı" };
    static readonly Vector2[] centers = { new(36,389), new(36,288), new(219,188), new(36,339),
        new(219,288), new(36,188), new(219,339), new(219,237), new(36,237) };
    readonly GuidedBench lab;
    readonly TMP_Text reset;
    readonly RawImage[] icons = new RawImage[9];
    readonly RawImage poster;
    readonly Texture2D matrix, signs;
    readonly ExperimentData data;
    readonly Vector2 copyPosition;
    int page;

    public SafetyBoard(GuidedBench lab, TMP_Text reset, ExperimentData data)
    {
        this.lab = lab;
        this.reset = reset;
        this.data = data;
        copyPosition = lab.copy.rectTransform.anchoredPosition;
        matrix = Resources.Load<Texture2D>("LabKit/DepolamaMatrisi");
        signs = Resources.Load<Texture2D>("LabKit/TemelUyari");
        poster = Image("Kaynak");
        for (int i=0; i<icons.Length; i++)
        {
            var icon = icons[i] = Image(names[i]);
            icon.texture = signs;
            icon.uvRect = new Rect((centers[i].x-24)/387f,1-(centers[i].y+24)/516f,48/387f,48/516f);
        }
    }

    RawImage Image(string name)
    {
        var img = new GameObject(name,typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
        img.transform.SetParent(lab.copy.transform.parent,false);
        img.raycastTarget = false;
        img.gameObject.SetActive(false);
        return img;
    }

    public void Hide()
    {
        page = 0;
        foreach (var icon in icons) icon.gameObject.SetActive(false);
        poster.gameObject.SetActive(false);
        lab.heading.gameObject.SetActive(true);
        lab.copy.gameObject.SetActive(true);
        lab.caption.gameObject.SetActive(true);
        lab.copy.rectTransform.anchoredPosition = copyPosition;
    }

    public void Show()
    {
        Hide();
        var a = data.reagent;
        var b = data.targetChemical;
        var flags = a.hazards | b.hazards | data.additionalHazards;
        int count = 0;
        string hazards = "";
        for (int i=0; i<icons.Length; i++)
        {
            if (((int)flags & (1<<i)) == 0) continue;
            var icon = icons[i];
            icon.gameObject.SetActive(true);
            icon.rectTransform.sizeDelta = new Vector2(76,76);
            icon.rectTransform.anchoredPosition = new Vector2(484 - count%3*84, 158 - count/3*84);
            hazards += (count++ == 0 ? "" : " + ") + names[i];
        }
        lab.caption.text = data.effect == ExperimentData.ReactionEffect.Peroxide
            ? "Tahriş • Sağlık riski • Oksitleyici gaz"
            : a.chemicalFormula + " / " + b.chemicalFormula + "     " + hazards;
        if (!string.IsNullOrWhiteSpace(data.hazardSummary)) lab.caption.text = data.hazardSummary;
        lab.copy.rectTransform.sizeDelta = new Vector2(800,182);
        lab.copy.rectTransform.anchoredPosition = new Vector2(-122,-22);
        lab.copy.text = string.IsNullOrWhiteSpace(data.storageNote) ? StorageGuide.Describe(a,b) : data.storageNote;
        lab.actionLabel.text = "Ekipman";
        reset.text = "Matris";
    }

    public bool ClosePoster()
    {
        if (page == 0) return false;
        Show();
        return true;
    }

    public void Cycle()
    {
        page = page%3+1;
        foreach (var icon in icons) icon.gameObject.SetActive(false);
        lab.heading.gameObject.SetActive(false);
        lab.caption.gameObject.SetActive(false);
        lab.copy.rectTransform.sizeDelta = new Vector2(430,342);
        lab.copy.rectTransform.anchoredPosition = new Vector2(302,63);
        lab.copy.text = page switch {
            1 => "<color=#59EAC9>DEPOLAMA</color>\nSatır ve sütunun kesişimini bul.\n+  Aynı alan mümkün\n−  Ayrı tut\n!   Ek önlem gerekli\nÖzel uyarılara öncelik ver.",
            2 => "<color=#59EAC9>İŞARETLER   1 / 2</color>\nAlev yanıcı maddeyi, alevli daire oksitleyici maddeyi gösterir. Patlayan bomba patlama tehlikesi demektir.",
            _ => "<color=#59EAC9>İŞARETLER   2 / 2</color>\nEl ve metal üzerine dökülen sıvı korozif maddeyi gösterir. Mavi simgeler gerekli koruyucu ekipmanı belirtir."
        };
        poster.gameObject.SetActive(true);
        poster.texture = page == 1 ? matrix : signs;
        poster.uvRect = page == 1 ? new Rect(0,0,1,1) : new Rect(0,page==2 ? .48f : 0,1,.52f);
        poster.rectTransform.sizeDelta = page == 1 ? new Vector2(280,372) : new Vector2(486,337);
        poster.rectTransform.anchoredPosition = new Vector2(-198,65);
        lab.actionLabel.text = "Özete dön";
        reset.text = page == 1 ? "İşaretler 1" : page == 2 ? "İşaretler 2" : "Matris";
    }
}
