using System;
using System.Drawing;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
      Petshop pet = new Petshop();

        Cachorro dog1 = new Cachorro("Jack", 5, "Husky");
        Gato cat1 = new Gato("Mia", 2, "preto");
        Passaro bird1 = new Passaro("Joy", 4, "Canario");

        pet.AdicionarAnimal(dog1);
        pet.AdicionarAnimal(cat1);
        pet.AdicionarAnimal(bird1);

        pet.ListarAnimais();
    }
    
}

public class Animal 
{
    public string Nome;
    public int Idade;
    public Animal( string N , int I )
{
    Nome = N; 
    Idade = I; 
}
public virtual void EmitirSom()
{
    Console.WriteLine("som generico");
}
public virtual void ExibirInfo()
{
Console.WriteLine($"Nome: {Nome} , Idade{Idade}");
}

}

class Cachorro : Animal
{
    public string Raca;
    public Cachorro(string n, int i, string r)  : base(n, i)
    {
        Raca = r;
    }

    public override void EmitirSom()
{
    Console.WriteLine("au-au");
}
public override void ExibirInfo()
{
    Console.WriteLine($"Nome{Nome}, Idade{Idade}, Raca{Raca}");
}
}

class Gato : Animal 
{
    public string Cor;
    public Gato (string n, int i, string c) : base(n, i)
    {
        Cor = c;
    }
    public override void EmitirSom()
{
    Console.WriteLine("miau");
}
public override void ExibirInfo()
{
    Console.WriteLine($"Nome{Nome}, Idade{Idade},Cor{Cor}");
}
}


class Passaro : Animal
{
    public string especie;
    public Passaro (string n, int i, string e) : base (n,i)
    {
        especie = e;
    }

    public override void EmitirSom()
{
    Console.WriteLine("piu-piu");
}
public override void ExibirInfo()
{
    Console.WriteLine($"Nome{Nome}, Idade{ Idade},Especie{especie}");
}
}

 public class Petshop 
{
public List<Animal> Animais = new List<Animal>();

public void AdicionarAnimal(Animal a)
    {
       Animais.Add(a);
      
    }
    public void ListarAnimais()
    {
        foreach (Animal a in Animais)
        {
            a.ExibirInfo();
            a.EmitirSom();
            
        }

}

}
























