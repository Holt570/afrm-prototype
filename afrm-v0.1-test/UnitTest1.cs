using System.IO.Pipelines;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace afrm_v0._1_test;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        Fuel_Range_Management new_flight = new Fuel_Range_Management();
        string error = new_flight.Read_Input_File("C:/repos/afrm-prototype/afrm/input_data/flight_data_1.csv"); // path to flight data file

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
}
