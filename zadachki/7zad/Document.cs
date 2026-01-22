namespace _7zad
{
    internal class Document
    {
        public Document(string name, int pages)
        {
            Name = name;
            Pages = pages;
        }

        public object Name { get; internal set; }
        public object Pages { get; internal set; }
    }
}