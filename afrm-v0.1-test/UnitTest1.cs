using System.IO.Pipelines;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace afrm_v0._1_test;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        //Tests requirements AFRM-001, AFRM-002 and AFRM-003, calculated fuel greater than planned fuel

        Fuel_Range_Management new_flight = new Fuel_Range_Management();
        string error = new_flight.Read_Input_File("C:/repos/afrm-prototype/afrm-v0.1-test/input_data/flight_data_1.csv"); // path to flight data file

        if (error == "")
        {
            new_flight.Calulate_Fuel();
            new_flight.Output_Result();
        }
        else
        {
            Console.WriteLine(error);
        }
        
        string expected_result = "Calculated fuel exceeds planned fuel by 13165.11 litres.";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test2()
    {
        //Tests requirements AFRM-001, AFRM-002 and AFRM-003, planned fuel greater than calculated fuel

        Fuel_Range_Management new_flight = new Fuel_Range_Management();
        string error = new_flight.Read_Input_File("C:/repos/afrm-prototype/afrm-v0.1-test/input_data/flight_data_2.csv"); // path to flight data file

        if (error == "")
        {
            new_flight.Calulate_Fuel();
            new_flight.Output_Result();
        }
        else
        {
            Console.WriteLine(error);
        }
        
        string expected_result = "Planned fuel exceeds calculated fuel by 569 litres.";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test3()
    {
        //Tests requirement AFRM-005, planned fuel exceeds maximum

        Fuel_Range_Management new_flight = new Fuel_Range_Management();
        string error = new_flight.Read_Input_File("C:/repos/afrm-prototype/afrm-v0.1-test/input_data/flight_data_3.csv"); // path to flight data file

        if (error == "")
        {
            new_flight.Calulate_Fuel();
            new_flight.Output_Result();
        }
        else
        {
            Console.WriteLine(error);
        }
        
        string expected_result = "ERROR: Planned fuel quantity exceeds aircraft maximum\n";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test4()
    {
        //Tests requirement AFRM-004, invalid input type

        Fuel_Range_Management new_flight = new Fuel_Range_Management();
        string error = new_flight.Read_Input_File("C:/repos/afrm-prototype/afrm-v0.1-test/input_data/flight_data_4.csv"); // path to flight data file

        if (error == "")
        {
            new_flight.Calulate_Fuel();
            new_flight.Output_Result();
        }
        else
        {
            Console.WriteLine(error);
        }
        
        string expected_result = "ERROR: Invalid Input";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test5()
    {
        //Tests requirement AFRM-005, planned load exceeds maximum

        Fuel_Range_Management new_flight = new Fuel_Range_Management();
        string error = new_flight.Read_Input_File("C:/repos/afrm-prototype/afrm-v0.1-test/input_data/flight_data_5.csv"); // path to flight data file

        if (error == "")
        {
            new_flight.Calulate_Fuel();
            new_flight.Output_Result();
        }
        else
        {
            Console.WriteLine(error);
        }
        
        string expected_result = "ERROR: Planned load weight exceeds aircraft maximum\n";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test6()
    {
        //Tests requirement AFRM-004, invalid aircraft type

        Fuel_Range_Management new_flight = new Fuel_Range_Management();
        string error = new_flight.Read_Input_File("C:/repos/afrm-prototype/afrm-v0.1-test/input_data/flight_data_6.csv"); // path to flight data file

        if (error == "")
        {
            new_flight.Calulate_Fuel();
            new_flight.Output_Result();
        }
        else
        {
            Console.WriteLine(error);
        }
        
        string expected_result = "ERROR: Aircraft type not recognised";
        Assert.Equal(expected_result, new_flight.result);
    }

    [Fact]
    public void Test7()
    {
        //Tests requirements AFRM-001, AFRM-002 and AFRM-003, cruise altitude of 36000 feet

        Fuel_Range_Management new_flight = new Fuel_Range_Management();
        string error = new_flight.Read_Input_File("C:/repos/afrm-prototype/afrm-v0.1-test/input_data/flight_data_7.csv"); // path to flight data file

        if (error == "")
        {
            new_flight.Calulate_Fuel();
            new_flight.Output_Result();
        }
        else
        {
            Console.WriteLine(error);
        }
        
        string expected_result = "Planned fuel exceeds calculated fuel by 6285 litres.";
        Assert.Equal(expected_result, new_flight.result);
    }
}
