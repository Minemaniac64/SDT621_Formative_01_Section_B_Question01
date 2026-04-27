using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmfuleniMunicipalityConsoleApplication
{
    internal class ServiceRequests
    {
        static void Main(string[] args)
        {   //Makes sure th program runs constantly
            bool running = true;
            while (running)
            {   //try to run the porgram
                try
                {   //Show title of program
                    Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");
                    //Ask user how many tenats they want to register
                    Console.Write("How many residents do you want to register? ");
                    int residentCount = Convert.ToInt32(Console.ReadLine()); //Assign value to local veribale
                    //Check with the asumption the user inputted 0
                    if (residentCount == 0)
                    {   //Have the user ass tenants
                        Console.WriteLine("Let's get some tenants.");
                        continue; //Exit loop and start again
                    }
                    else //If their is tenants
                    {   //Asighn value to residnets array threw calling a mwthod
                        string[] residents = CaptureResidents(residentCount);
                        Console.Write("\n\nHow many service requests do you want to log? "); //Ask the user services(problems) they want to log
                        int requestCount = Convert.ToInt32(Console.ReadLine()); //Convert the input to integer
                        if (requestCount == 0) //Check with asumption user said no problems were needed
                        {   //Inform user of this
                            Console.WriteLine("No problem then");
                            Environment.Exit(0); //Exit the program
                            running = false; // End the program if their are no problems
                        }
                        else //if their are problems
                        {   //get array data from secondary method
                            string[] requests = CaptureServiceRequests(requestCount, residents);
                            ProcessRequests(residents, requests); //Get data from the third method
                            Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk."); //End the program
                            Console.ReadLine();

                            running = false; // Stops loop after successful run
                        }
                    }
                } //Catches any errors that might occour
                catch (FormatException)
                {   //Inform user of this
                    Console.WriteLine("\ninvalid input!\n");
                }
                catch (Exception ex)
                {   //Infor user of error
                    Console.WriteLine("\nError: " + ex);
                }
            }
            
        }

        static string[] CaptureResidents(int residentCount) //This is the Capture Residents information method
        {   //Try and see if the programm runs
            try
            {   //Store the information into the array
                string[] residents = new string[residentCount];
                //Go threw the array to see how many residents their are
                for (int i = 0; i < residentCount; i++)
                {   //Show resident number
                    Console.WriteLine($"\n--- Resident {i + 1} ---");
                    Console.Write("Name: "); //Get resident name
                    string residentName = Console.ReadLine(); //Store resident name

                    Console.Write("Address: "); //Get resident adress
                    string residentLocation = Console.ReadLine(); //Store resident adress

                    Console.Write("Account Number: "); //Get resident account number
                    string residentAccountNumber = Console.ReadLine(); //Store account number

                    Console.Write("Monthly Utility Usage(kWh or litres): "); //get the amount if utilities used in the month
                    string residentUsage = Console.ReadLine(); //Store that data
                    //Store all the data ina structured order in the array
                    residents[i] =  residentName + ",\n" +
                                    residentLocation + ",\n" +
                                    residentAccountNumber + ",\n" +
                                    residentUsage;
                }
                return residents; //return the results to the main method
            }
            catch (FormatException) //Catch any exceptions with formatting
            {   //Inform user of the enrrpr in formatting
                Console.WriteLine("\nInvalid input.\n");
                return new string[0]; //Return the data so that method may run and progam can run
            }
            catch (Exception ex) //Catch any unexpected error
            {   //Inform user of the error
                Console.WriteLine("\nError: " + ex);
                return new string[0]; //Return the data so that method may run and progam can run
            }
        }

        static string[] CaptureServiceRequests(int requestCount, string[] residents) //This is service request method
        {   //Create the request array and inport the request count
            string[] requests = new string[requestCount];
            try //try to see if program runs
            {   //Go threw the array 
                for (int i = 0; i < requestCount; i++)
                {   //Title the methods function
                    Console.WriteLine($"\n--- Service Request {i + 1} ---");
                    Console.Write($"Select resident by number (1 of {requestCount}): "); //Get the resident by their number
                    for (int j = 0; j < residents.Length; j++) //Go threw the array in residents until inutted number matches 
                    {   //Split the data where a , is found
                        string[] data = residents[j].Split(',');
                    }
                    //Get the residetnnumber and ensure that the 0/1\2 are not infron tof the string and input it in veriable
                    int residentNumber = Convert.ToInt32(Console.ReadLine()) - 1;
                    Console.Write("Requast Type(e.g. Water Outage, Burst pipe): "); //Get the outage type
                    string requestType = Console.ReadLine(); //Assign responce 
                    Console.Write("Priority Level: (1 - 5): "); //Get the priority of the problem
                    int priorityLevel = Convert.ToInt32(Console.ReadLine()); //Assign responce
                    Console.Write("Severity Level (1 - 10): "); //Get how severe the problem is
                    int severetyLevel = Convert.ToInt32(Console.ReadLine()); //Assign responce
                    Console.Write("Estimated Resolution Hours: "); //Get th estimates time it will tske to resolve problem
                    double estimatedHours = Convert.ToDouble(Console.ReadLine()); //Assign responce
                    //Arrange the data in the request array in a structured manor
                    requests[i] = residentNumber + "," +
                                  requestType + "," +
                                  priorityLevel + "," +
                                  severetyLevel + "," +
                                  estimatedHours;
                }   //Return the data to the main method
                return requests;
            }   //Catch any exceptions in the code
            catch (Exception ex)
            {   //Display the exceptions
                Console.WriteLine($"Error: {ex}");
                return new string[0]; //return data so that the programs runs and return all data types
            }
        }

        static void ProcessRequests(string[] residents, string[] requests) //This is the process request method
        {   //Try to run the method
            try
            {
                // Create veribale to store highest urgency
                double highestUrgency = 0;
                // create veriable for highest request
                int highestIndex = 0;
                // Go threw each request in the requests array
                for (int i = 0; i < requests.Length; i++)
                {
                    // Split the dta in the array when , is found
                    string[] req = requests[i].Split(',');
                    // Validate the lenght of the request data
                    if (req.Length < 5)
                    { //Continue with the porgram if it is true
                        continue;
                    }

                    // Identify resident in the request data lenght optained
                    int residentIndex = Convert.ToInt32(req[0]); //First Position
                    // Split resident details when a , is found
                    string[] res = residents[residentIndex].Split(',');
                    // Extract resident info
                    string name = res[0]; //Fiirst position in resident infomation
                    double usage = Convert.ToDouble(res[3]); //the forth position
                    // Extract request data
                    string type = req[1]; //Request data second position
                    int priority = Convert.ToInt32(req[2]); // the third position
                    int severityType = Convert.ToInt32(req[3]); //the forth position
                    // Base resolution time in the fith position
                    double baseHours = Convert.ToDouble(req[4]);
                    // Calculate the urgency
                    double urgency = priority * severityType * 2;
                    // Calculate the adjusted time
                    double adjustedTime = baseHours + (severityType * 0.5);
                    // Calculate Household Impact Score
                    double householdImpact = usage * (severityType / 10.0);

                    // Display service report
                    Console.WriteLine("\n====Service Report====\n" +
                                     $"Resident: {name}\n" +
                                     $"Service Type: {type}\n" +
                                     $"Urgency Score: {urgency}\n" +
                                     $"Adjusted Resolution: {adjustedTime} hours\n" +
                                     $"Household Impact Score: {householdImpact:F2}");

                    // Track highest urgency request
                    if (urgency > highestUrgency)
                    {
                        highestUrgency = urgency;
                        highestIndex = i;
                    }
                }
                //write the final summary
                Console.WriteLine("\n==== FINAL MUNICIPAL SUMMARY ====");
                // Get highest request safely and split them
                string[] high = requests[highestIndex].Split(',');
                // Get the highest resident and convert it to a integer in the first position
                int highResident = Convert.ToInt32(high[0]); //the first position
                string[] resData = residents[highResident].Split(','); //Split the resident dst when a, is found
                double utilityUsage = Convert.ToDouble(resData[3]); //Convert the  usage data and convert it to a double
                int severity = Convert.ToInt32(high[3]); //Getthe severity data and convert it to string
                //Calculate the impact it will have
                double impact = utilityUsage * (severity / 10.0);
                //Get the data for the time it will take
                double highestAdjustedTime = Convert.ToDouble(high[4]);
                double highestUrgencyValue = highestUrgency; //Assigh the data to the urgency value

                // Display final summary data
                Console.WriteLine("Highest Priority Issue:\n" +
                                 $"Resident: {resData[0]}\n" +
                                 $"Service Type: {high[1]}\n" +
                                 $"Urgency Score: {highestUrgencyValue}\n" +
                                 $"Adjusted Resolution: {highestAdjustedTime} hours\n" +
                                 $"Household Impact Score: {impact:F2}");
            }   //Catch any exceptions with the format
            catch (FormatException)
            {   //Inform user of this
                Console.WriteLine("\nIncorrect Format"); //This is the only dta that needs to be returned as method is void and not string[]
            }
            catch (Exception ex) //Catches any exceptions
            {   //Display the exceptions
                Console.WriteLine($"Error: {ex}");
            }
        }
    }
}
