using System;
using System.Collections.Generic;

namespace rskibbe.com0com;

public class ComPortManager
{

    public const string DefaultCom0ComCliPath = @"C:\Program Files\com0com";

    public string Com0ComCliPath { get; set; }

    IReadOnlyCollection<ComPortPair> PortPairs { get; }

    public ComPortManager(string com0comCliPath = DefaultCom0ComCliPath)
    {
        Com0ComCliPath = com0comCliPath;
        PortPairs = [];
    }



}
