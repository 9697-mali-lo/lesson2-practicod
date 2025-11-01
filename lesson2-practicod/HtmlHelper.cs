using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.IO;
using System.Text.Json;
namespace lesson2_practicod
{
    internal class HtmlHelper
    {


        private static HtmlHelper _instance;
        public static HtmlHelper Instance => _instance ??= new HtmlHelper();

        public string[] HtmlTags { get; private set; }
        public string[] SelfClosingTags { get; private set; }

        private HtmlHelper()
        {
            HtmlTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlTags.json"));
            SelfClosingTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlVoidTags.json"));
        }


        public bool IsHtmlTag(string tagName) => HtmlTags.Contains(tagName);
        public bool IsSelfClosing(string tagName) => SelfClosingTags.Contains(tagName);
    }

}

