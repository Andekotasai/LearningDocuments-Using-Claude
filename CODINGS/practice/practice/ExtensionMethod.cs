namespace practice
{
    public static class ExtensionMethod
    {
        public static void ExtMethod(this StaticKeyWordConcept key,string Name)
        {

            Console.WriteLine(Name.ToUpper());

            Console.WriteLine(key.Name);
        }
    }
}
