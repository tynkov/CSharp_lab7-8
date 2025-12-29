using System;
namespace ClassLibrary1
{
    public enum eFavouriteFood
    {
        Meat,
        Plants,
        Everything
    }

    public enum eClassificationAnimal
    {
        Herbivores,
        Carnivores,
        Omnivores
    }
    [Anim("Animals are coool")]
    public abstract class Animal
    {
        public string Country { get; set; }
        public string Name { get; set; }
        public string WhatAnimal { get; set; }
        public bool HideFromOtherAnimals { get; set; }
        protected Animal(string name, string country, bool hideFromOtherAnimals)
        {
            Name = name;
            Country = country;
            HideFromOtherAnimals = hideFromOtherAnimals;
        }
        public abstract eFavouriteFood GetFavouriteFood();
        public abstract string SayHello();
        public abstract eClassificationAnimal GetClassification();
    }

    [Anim("Nobody eats it")]
    public class Lion : Animal
    {
        public Lion(string name, string country, bool hideFromOtherAnimals) : base(name, country, hideFromOtherAnimals)
        {
            WhatAnimal = "Lion";
        }

        public override string SayHello()
        {
            return "rrrrr";
        }

        public override eClassificationAnimal GetClassification()
        {
            return eClassificationAnimal.Carnivores;
        }

        public override eFavouriteFood GetFavouriteFood()
        {
            return eFavouriteFood.Meat;
        }
    }

    [Anim("Oh yeah, burger")]
    public class Cow : Animal
    {
        public Cow(string name, string country, bool hideFromOtherAnimals) : base(name, country, hideFromOtherAnimals)
        {
            WhatAnimal = "Cow";
        }

        public override string SayHello()
        {
            return "Moooooo";
        }

        public override eClassificationAnimal GetClassification()
        {
            return eClassificationAnimal.Herbivores;
        }

        public override eFavouriteFood GetFavouriteFood()
        {
            return eFavouriteFood.Plants;
        }
    }

    [Anim("Bacon in the future")]
    public class Pig : Animal
    {
        public Pig(string name, string country, bool hideFromOtherAnimals) : base(name, country, hideFromOtherAnimals)
        {
            WhatAnimal = "Pig";
        }

        public override string SayHello()
        {
            return "oink";
        }

        public override eClassificationAnimal GetClassification()
        {
            return eClassificationAnimal.Omnivores;
        }

        public override eFavouriteFood GetFavouriteFood()
        {
            return eFavouriteFood.Everything;
        }
    }

    public class AnimAttribute : Attribute
    {
        public string comment { get; }
        public AnimAttribute(string commemnt) => comment = commemnt;
    }

}