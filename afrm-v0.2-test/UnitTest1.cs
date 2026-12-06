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
        
        string expected_result = "Calculated fuel exceeds planned fuel by 13165.11 litres.";
        Assert.Equal(expected_result, new_flight.result);
    }
}
