using System.ComponentModel.DataAnnotations;
using System.Drawing;

namespace SantasRoutePlanner
{
    internal class Program
    {
        // Create a structure to store the house data

        struct House
        {
            public string HouseID, status;
            public int X, Y, weight;
            public bool visited;
            public House(string HouseID, int X, int Y, int weight, string status, bool visited)
            {
                this.HouseID = HouseID;
                this.X = X;
                this.Y = Y;
                this.weight = weight;
                this.status = status;
                this.visited = visited;
            }
        }

        static void Main(string[] args)
        {
            StreamReader santa = new StreamReader("houseData.txt");

            // guidelines on how to get the data from the text file
            // you will need to replace this with your code for the task
            string line = "";
            while (!santa.EndOfStream)
            {
                line += santa.ReadLine();
                line += ',';
            }
            //Console.WriteLine(line);
            //string line = santa.ReadLine();
            string[] lineDataSplit = line.Split(','); // creates an array by splitting the line by ,
            //Console.WriteLine(lineDataSplit[0]);
            //Console.WriteLine(lineDataSplit[1]);
            //Console.WriteLine(lineDataSplit[2]); // oututs the first value of the line
            ////

            int numOfHouses = lineDataSplit.Length / 5;
            House[] houses = new House[numOfHouses];

            for (int i = 0; i < numOfHouses; i++)
            {
                houses[i] = new House();
                houses[i].HouseID = lineDataSplit[0 + (i * 5)];
                houses[i].X = Convert.ToInt32(lineDataSplit[1 + (i * 5)]);
                houses[i].Y = Convert.ToInt32(lineDataSplit[2 + (i * 5)]);
                houses[i].weight = Convert.ToInt32(lineDataSplit[3 + (i * 5)]);
                houses[i].status = lineDataSplit[4 + (i * 5)];
                houses[i].visited = false;
            }

            //Console.WriteLine(houses[1].HouseID + houses[1].status);

            int numOfNice = 0;
            double currentX = 0, currentY = 0;
            double distance, bronzeDistance = 0;
            for (int i = 0; i < numOfHouses; i++)
            {
                if (houses[i].status == "Nice")
                {
                    numOfNice++;
                    distance = Math.Sqrt(Math.Pow(houses[i].X - currentX, 2) + Math.Pow(houses[i].Y - currentY, 2));
                    bronzeDistance += distance;
                    currentX = houses[i].X;
                    currentY = houses[i].Y;
                }
            }
            distance = Math.Sqrt(Math.Pow(0 - currentX, 2) + Math.Pow(0 - currentY, 2));
            bronzeDistance += distance;
            currentX = 0;
            currentY = 0;

            Console.WriteLine("Bronze: " + Math.Round(bronzeDistance, 2));

            int lowestID = 0;
            double lowestX = 0, lowestY = 0;
            double lowestDistance = houses[0].X, silverDistance = 0;
            for (int a = 0; a < numOfNice; a++)
            {
                for (int i = 0; i < numOfHouses; i++)
                {
                    if (houses[i].status == "Nice" && houses[i].visited == false)
                    {
                        distance = Math.Sqrt(Math.Pow(houses[i].X - currentX, 2) + Math.Pow(houses[i].Y - currentY, 2));
                        if (distance < lowestDistance)
                        {
                            lowestDistance = distance;
                            lowestID = i;
                            lowestX = houses[i].X;
                            lowestY = houses[i].Y;
                        }
                    }
                }
                silverDistance += lowestDistance;
                lowestDistance = 99999;
                houses[lowestID].visited = true;
                currentX = houses[lowestID].X;
                currentY = houses[lowestID].Y;
            }
            distance = Math.Sqrt(Math.Pow(0 - currentX, 2) + Math.Pow(0 - currentY, 2));
            silverDistance += distance;
            currentX = 0;
            currentY = 0;

            Console.WriteLine();
            Console.WriteLine("Silver: " + Math.Round(silverDistance, 2));
            Console.WriteLine(Math.Round((bronzeDistance - silverDistance) / bronzeDistance * 100, 2) + "% reduction");
        }
    }
}
