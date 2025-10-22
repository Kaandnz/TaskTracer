//Bu bir deneme mesajidir
public class Task
{
    int id;
    string description;
    string status;
    DateTime CreatedAt;
    DateTime UpdatedAt;

}
public static class Program
{
    public static void Main()
    {
        Console.WriteLine("Ne Yapmak Istersiniz:\n1.Gorev Ekle\n2.Gorev Guncelle\n3.Gorev Sil\n4.Gorev Statusu guncelle\n5.Gorevleri Listele\n6.Tamamlanmis Gorevleri Goruntule\n7.Tamamlanmamis Gorevleri Goruntule\n8.Devam Eden Gorevleri Goruntule");

        List<String> Tasks = [];
        string choosedNumber = Console.ReadLine();
        int choosedNumberInt = Int32.Parse(choosedNumber);
        int i = 1;
        System.Console.WriteLine(choosedNumber);

        switch (choosedNumberInt)
        {
            case 1:
                System.Console.WriteLine("Listeye eklemek istediginiz gorevleri sirayla yaziniz(Cikmak icin 'E' Tusuna basin)");
                while (i > 0)
                {
                    string toDoTask = Console.ReadLine();
                    if (toDoTask == "E")
                    {
                        i = 0;
                    }
                    else
                    {
                        Tasks.Add(toDoTask);
                        System.Console.WriteLine("\n\n");
                    }

                }

                break;

        }

        foreach (string task in Tasks)
        {
            System.Console.WriteLine(task);
        }

    }
}

