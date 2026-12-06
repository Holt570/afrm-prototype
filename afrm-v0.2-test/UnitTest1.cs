namespace afrm_v0._2_test;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        int total_flights = 1;
        string filepath = "C:/repos/afrm-prototype/afrm/input_data/flight_data_1.csv";

        Fuel_Range_Management new_flight = new Fuel_Range_Management();

        for (int flight_num = 1; flight_num <= total_flights; flight_num++)
        {
            string error = new_flight.Read_Input_File(filepath, flight_num); // path to flight data file

            if (error == "")
            {
                new_flight.Calulate_Fuel();

                if (!new_flight.Output_Result(flight_num))
                {
                   break; 
                }
            }
            else
            {
                Console.WriteLine(error);
                break;
            }
        }
        
        string expected_result = "[Flight 1] Calculated fuel exceeds planned fuel by 13165.11 litres.";
        Assert.Equal(expected_result, new_flight.result);
    }
    
    [Fact]
    public void Test2()
    {
        int total_flights = 1;
        string filepath = "C:/repos/afrm-prototype/afrm/input_data/flight_data_2.csv";

        Fuel_Range_Management new_flight = new Fuel_Range_Management();

        for (int flight_num = 1; flight_num <= total_flights; flight_num++)
        {
            string error = new_flight.Read_Input_File(filepath, flight_num); // path to flight data file

            if (error == "")
            {
                new_flight.Calulate_Fuel();

                if (!new_flight.Output_Result(flight_num))
                {
                   break; 
                }
            }
            else
            {
                Console.WriteLine(error);
                break;
            }
        }
        
        string expected_result = "[Flight 1] Planned fuel exceeds calculated fuel by 569 litres.";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test3()
    {
        int total_flights = 1;
        string filepath = "C:/repos/afrm-prototype/afrm/input_data/flight_data_3.csv";

        Fuel_Range_Management new_flight = new Fuel_Range_Management();

        for (int flight_num = 1; flight_num <= total_flights; flight_num++)
        {
            string error = new_flight.Read_Input_File(filepath, flight_num); // path to flight data file

            if (error == "")
            {
                new_flight.Calulate_Fuel();

                if (!new_flight.Output_Result(flight_num))
                {
                   break; 
                }
            }
            else
            {
                Console.WriteLine(error);
                break;
            }
        }
        
        string expected_result = "[Flight 1] ERROR: Planned fuel quantity exceeds aircraft maximum\n";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test4()
    {
        int total_flights = 1;
        string filepath = "C:/repos/afrm-prototype/afrm/input_data/flight_data_4.csv";

        Fuel_Range_Management new_flight = new Fuel_Range_Management();

        for (int flight_num = 1; flight_num <= total_flights; flight_num++)
        {
            string error = new_flight.Read_Input_File(filepath, flight_num); // path to flight data file

            if (error == "")
            {
                new_flight.Calulate_Fuel();

                if (!new_flight.Output_Result(flight_num))
                {
                   break; 
                }
            }
            else
            {
                Console.WriteLine(error);
                break;
            }
        }
        
        string expected_result = "[Flight 1] ERROR: Invalid Input";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test5()
    {
        int total_flights = 1;
        string filepath = "C:/repos/afrm-prototype/afrm/input_data/flight_data_5.csv";

        Fuel_Range_Management new_flight = new Fuel_Range_Management();

        for (int flight_num = 1; flight_num <= total_flights; flight_num++)
        {
            string error = new_flight.Read_Input_File(filepath, flight_num); // path to flight data file

            if (error == "")
            {
                new_flight.Calulate_Fuel();

                if (!new_flight.Output_Result(flight_num))
                {
                   break; 
                }
            }
            else
            {
                Console.WriteLine(error);
                break;
            }
        }
        
        string expected_result = "[Flight 1] ERROR: Planned load weight exceeds aircraft maximum\n";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test6()
    {
        int total_flights = 1;
        string filepath = "C:/repos/afrm-prototype/afrm/input_data/flight_data_6.csv";

        Fuel_Range_Management new_flight = new Fuel_Range_Management();

        for (int flight_num = 1; flight_num <= total_flights; flight_num++)
        {
            string error = new_flight.Read_Input_File(filepath, flight_num); // path to flight data file

            if (error == "")
            {
                new_flight.Calulate_Fuel();

                if (!new_flight.Output_Result(flight_num))
                {
                   break; 
                }
            }
            else
            {
                Console.WriteLine(error);
                break;
            }
        }
        
        string expected_result = "[Flight 1] ERROR: Aircraft type not recognised";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test7()
    {
        int total_flights = 1;
        string filepath = "C:/repos/afrm-prototype/afrm/input_data/flight_data_7.csv";

        Fuel_Range_Management new_flight = new Fuel_Range_Management();

        for (int flight_num = 1; flight_num <= total_flights; flight_num++)
        {
            string error = new_flight.Read_Input_File(filepath, flight_num); // path to flight data file

            if (error == "")
            {
                new_flight.Calulate_Fuel();

                if (!new_flight.Output_Result(flight_num))
                {
                   break; 
                }
            }
            else
            {
                Console.WriteLine(error);
                break;
            }
        }
        
        string expected_result = "[Flight 1] Planned fuel exceeds calculated fuel by 6285 litres.";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test8()
    {
        int total_flights = 2;
        string filepath = "C:/repos/afrm-prototype/afrm/input_data/flight_data_8.csv";

        Fuel_Range_Management new_flight = new Fuel_Range_Management();

        for (int flight_num = 1; flight_num <= total_flights; flight_num++)
        {
            string error = new_flight.Read_Input_File(filepath, flight_num); // path to flight data file

            if (error == "")
            {
                new_flight.Calulate_Fuel();

                if (!new_flight.Output_Result(flight_num))
                {
                   break; 
                }
            }
            else
            {
                Console.WriteLine(error);
                break;
            }
        }
        
        string expected_result = "[Flight 2] Planned fuel exceeds calculated fuel by 11570 litres.";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test9()
    {
        int total_flights = 2;
        string filepath = "C:/repos/afrm-prototype/afrm/input_data/flight_data_9.csv";

        Fuel_Range_Management new_flight = new Fuel_Range_Management();

        for (int flight_num = 1; flight_num <= total_flights; flight_num++)
        {
            string error = new_flight.Read_Input_File(filepath, flight_num); // path to flight data file

            if (error == "")
            {
                new_flight.Calulate_Fuel();

                if (!new_flight.Output_Result(flight_num))
                {
                   break; 
                }
            }
            else
            {
                Console.WriteLine(error);
                break;
            }
        }
        
        string expected_result = "[Flight 2] Calculated fuel exceeds planned fuel by 12596.11 litres.";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test10()
    {
        int total_flights = 2;
        string filepath = "C:/repos/afrm-prototype/afrm/input_data/flight_data_10.csv";

        Fuel_Range_Management new_flight = new Fuel_Range_Management();

        for (int flight_num = 1; flight_num <= total_flights; flight_num++)
        {
            string error = new_flight.Read_Input_File(filepath, flight_num); // path to flight data file

            if (error == "")
            {
                new_flight.Calulate_Fuel();

                if (!new_flight.Output_Result(flight_num))
                {
                   break; 
                }
            }
            else
            {
                Console.WriteLine(error);
                break;
            }
        }
        
        string expected_result = "[Flight 1] ERROR: Invalid Input";
        Assert.Equal(expected_result, new_flight.result);
    }
}
