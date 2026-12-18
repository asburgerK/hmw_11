using System;


class Building
{
    private static int count = 0;



    private int floors { get; set; }
    private int id { get; set; }
    private double tall { get; set; }

    private int apartments { get; set; }

    private int entrances { get; set; }


    /*public void SetFloors(int floors)
    {
        this.floors = floors;
    }
    public void SetId()
    {
        count++;
        this.id = count;
    }
    public void SetTall(double tall)
    {
        this.tall = tall;
    }
    public void SetApartments(int apartments)
    {
        this.apartments = apartments;
    }
    public void SetEntrances(int entrances)
    {
        this.entrances = entrances;
    }*/

    private double FloorTall => this.tall / this.floors;


    /*private void SetFloorTall()
    {
        this.floorTall = this.tall / (double)this.floors;
    }
    */
    private double ApartmentsInEntrance => (double)this.apartments / this.entrances;


    /*private void SetApartmentsInEntrance()
    {
        this.apartmentsInEntrance = this.apartments / this.entrances;
    }
        */

    private double ApartmentsInFloor => (double)this.apartments / (this.entrances * this.floors); 
    /*private void SetApartmentsInFloor()
    {
        this.apartmentsInFloor = this.apartments / (this.entrances * this.floors);
    }
    */

    /*
    public int GetFloors() => this.floors;
    public int GetId() => this.id;
    public double GetTall() => this.tall;
    public int GetApartments() => this.apartments;
    public int GetEntrances() => this.entrances;
    public double GetFloorTall() => this.floorTall;
    public int GetApartmentsInEntrance() => this.apartmentsInEntrance;
    public int GetApartmentsInFloor() => this.apartmentsInFloor;
    */


    public void ShowInfo()
    {
        Console.WriteLine($"Id: {id}");
        Console.WriteLine($"Floors: {floors}");
        Console.WriteLine($"Tall: {tall}");
        Console.WriteLine($"Apartments: {apartments}");
        Console.WriteLine($"Entrances: {entrances}");
        Console.WriteLine($"Floor tall: {FloorTall}");
        Console.WriteLine($"Apartments in entrance:{ApartmentsInEntrance}");
        Console.WriteLine($"Apartments in floor: {ApartmentsInFloor}");
    }


    public Building(int floors, double tall, int apartments, int entrances)
    {
        this.floors = floors;
        this.id = ++count;
        this.tall = tall;
        this.apartments = apartments;
        this.entrances = entrances;
     
    }

}

class ManyBuildings
{
    private Building[] buildings = new Building[10];

    public Building this[int i]
    {
        get => buildings[i];
        set => buildings[i] = value;
    }
     public void ShowAllBuildingsInfo()
    {
        foreach (var building in buildings)
        {
            if (building != null)
            {
                building.ShowInfo();
                Console.WriteLine();
            }
        }
    }
}

public class Program
{
    static void Main(string[] args)
    {
        Building building1 = new Building(5, 15.5, 20, 2);
        building1.ShowInfo();
        Console.WriteLine();
        Building building2 = new Building(10, 30.0, 40, 4);
        building2.ShowInfo();
    }

   
}


