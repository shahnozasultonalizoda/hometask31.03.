public class Gauge
{
    public int Value {get; set;}
    public Gauge()
    {
        Value = 0;
    }

    public void Enhance()
    {
        if(Value < 5)
        {
            Value++;
        }
    }

    public void Decrease()
    {
        if(Value > 0)
        {
            Value--;
        }
    }

    public bool Full()
    {
        if(Value == 5)
        {
            return true;
        }

        else
        {
            System.Console.WriteLine("ba 5 barobar nest");
            return false;
        }
    }
}