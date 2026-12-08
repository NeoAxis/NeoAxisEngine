#if !NO_LITE_DB
using System;
using System.Collections.Generic;
using static Dream.LiteDB.Constants;

namespace Dream.LiteDB.Engine
{
    /// <summary>
    /// Simple parameter class to be passed into IEnumerable classes loop ("ref" do not works)
    /// </summary>
    internal class Done
    {
        public bool Running = false;
        public int Count = 0;
    }
}
#endif