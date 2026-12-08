#if !NO_LITE_DB
using Dream.LiteDB.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using static Dream.LiteDB.Constants;

namespace Dream.LiteDB
{
    public enum ConnectionType
    {
        Direct,
        Shared
        // MimePipes
        // Tcp
        // Rest
    }
}
#endif