namespace rskibbe.com0com;

public class ComPortPair
{

    public ComPort PortA { get; }

    public ComPort PortB { get; }

    public ComPortPair(ComPort portA, ComPort portB)
    {
        PortA = portA;
        PortB = portB;
    }

}
