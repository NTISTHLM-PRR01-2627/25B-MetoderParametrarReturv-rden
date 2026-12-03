// Metod
// Parameter
// Returvärde
// Profil / gränssnitt

// int t = 9;

// Hello(Random.Shared.Next(10), "Micke");

ReadNumber();

(int hp, string name) character = Test();

Console.WriteLine(character.name);



// Console.WriteLine("Hur många gånger vill du slå Martin?");
// int n = ReadNumber();

// if (n > 4)
// {
//   Console.WriteLine("That seems excessive");
// }


Console.ReadLine();

static int ReadNumber()
{
  int n = 0;
  bool success = false;
  while (success == false)
  {
    Console.Write("Skriv en siffra: ");
    string nString = Console.ReadLine();
    success = int.TryParse(nString, out n);
  }

  return n;
}


static (int hp, string name) Test()
{
  return (5, "hej");
}



static string GimmeName()
{
  List<string> names = ["Micke", "Martin", "Liv"];
  int i = Random.Shared.Next(names.Count);
  string name = names[i];

  return name;
}


static void Hello(int num, string name)
{
  for (int i = 0; i < num; i++)
  {
    Console.WriteLine("Hello " + name + "!");
  }
}