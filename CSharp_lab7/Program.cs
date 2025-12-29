using ClassLibrary1;
using System;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Xml;
using System.Xml.Linq;
namespace Task1
{
    public class Program
    {
        static XElement CreateElement(Type type)
        {
            if (type.IsEnum)
            {
                var fiel = type.GetFields(BindingFlags.Static | BindingFlags.Public);
                XElement x = new XElement(type.Name);
                foreach (var item in fiel)
                {
                    x.Add($" {item.Name} ");
                }
                return x;

            }
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var construc = type.GetConstructors(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
            var meth = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly | BindingFlags.NonPublic);
            var attributes = type.GetCustomAttributes(typeof(AnimAttribute), false);
            XElement Class = new XElement(type.Name);
            XElement Constru = new XElement("Constructors");
            XElement Atrib = new XElement("Attributes");
            XElement Meth = new XElement("Methods");
            XElement Prop = new XElement("Properties");


            foreach (var item in construc)
            {
                XElement name = new XElement("Constructor", type.Name);
                Constru.Add(name);
            }

            foreach (var item in properties)
            {
                XElement name = new XElement("Property", item.Name);
                Prop.Add(name);
            }

            foreach (AnimAttribute item in attributes)
            {
                Atrib.Add(item.comment);
            }
            foreach (var item in meth)
            {
                if (item.Name.Contains("get_") || item.Name.Contains("set_"))
                {
                    continue;
                }
                XElement name = new XElement("Method", item.Name);
                Meth.Add(name);
            }

            Class.Add(Atrib);
            Class.Add(Constru);
            Class.Add(Prop);
            Class.Add(Meth);
            return Class;
        }

        static void Main()
        {
            XDocument AnimalList2 = new XDocument();
            XElement root = new XElement("Animals");
            root.Add(CreateElement(typeof(Animal)));
            root.Add(CreateElement(typeof(Lion)));
            root.Add(CreateElement(typeof(Cow)));
            root.Add(CreateElement(typeof(Pig)));
            root.Add(CreateElement(typeof(eClassificationAnimal)));
            root.Add(CreateElement(typeof(eFavouriteFood)));
            AnimalList2.Add(root);
            Console.WriteLine(AnimalList2);

        }
    }
}