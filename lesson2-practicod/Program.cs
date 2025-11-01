////using lesson2_practicod;
////using System;
////using System.Threading.Tasks;

////class Program
////{
////    static async Task Main(string[] args)
////    {
////        HtmlLoader loader = new HtmlLoader();
////        HtmlParser parser = new HtmlParser();
////        HtmlTreeBuilder builder = new HtmlTreeBuilder();

////        string url = "https://example.com";
////        string html = await loader.Load(url);

////        var parts = parser.SplitHtml(html);
////        var tree = builder.BuildTree(parts);

////        PrintTree(tree, 0);
////        // נניח שיש לך עץ HTML שנטען כבר
////        HtmlElement root = LoadHtmlTree();

////        // ונניח שיש לך סלקטור:
////        var selector = Selector.Parse("div#main .item.active");

////        // חיפוש
////        var results = root.FindBySelector(selector);

////        // הצגה
////        foreach (var element in results)
////        {
////            Console.WriteLine($"Tag: {element.Name}, Id: {element.Id}, Classes: {string.Join(',', element.Classes)}");
////        }

////    }

////    static void PrintTree(HtmlElement element, int level)
////    {
////        Console.WriteLine(new string(' ', level * 2) + element.Name + (element.Id != null ? $"#{element.Id}" : ""));
////        foreach (var child in element.Children)
////            PrintTree(child, level + 1);
////    }

////}
//using lesson2_practicod;
//using System;

//class Program
//{
//    static void Main(string[] args)
//    {
//        // בניית עץ HTML לבדיקה
//        var html = new HtmlElement { Name = "html" };
//        var body = new HtmlElement { Name = "body", Parent = html };
//        var div = new HtmlElement { Name = "div", Id = "main", Parent = body };
//        var p = new HtmlElement { Name = "p", Classes = { "item", "active" }, Parent = div };

//        html.Children.Add(body);
//        body.Children.Add(div);
//        div.Children.Add(p);

//        // הדגמת Selector
//        var selector = Selector.Parse("div#main .item.active");
//        selector.Print();

//        // חיפוש אלמנטים תואמים
//        var results = html.FindBySelector(selector);

//        Console.WriteLine("\nתוצאות החיפוש:");
//        foreach (var el in results)
//        {
//            Console.WriteLine($"Tag: {el.Name}, Id: {el.Id}, Classes: {string.Join(',', el.Classes)}");
//        }

//        Console.WriteLine("\nהושלם!");
//    }
//}
using lesson2_practicod;
using System;
using System.Threading.Tasks;
using System.Xml.Serialization;

class Program
{
    static async Task Main(string[] args)
    {
        var serializer = new HtmlSerializer();

        Console.WriteLine("טוען דף...");
        string html = await serializer.LoadAsync("https://example.com");

        Console.WriteLine("מפרק HTML...");
        var root = serializer.Parse(html);

        Console.WriteLine("מוכן! עכשיו נחפש אלמנטים עם selector: div p");
        var selector = Selector.Parse("div p");
        var results = root.FindBySelector(selector);

        Console.WriteLine($"נמצאו {results.Count} אלמנטים מתאימים:");
        foreach (var el in results)
        {
            Console.WriteLine($"<{el.Name}> Id={el.Id ?? "-"} Classes=[{string.Join(',', el.Classes)}]");
        }
    }
}
