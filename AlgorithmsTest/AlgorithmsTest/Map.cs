using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlgorithmsTest
{
    internal class Map
    {
        int globalTime;
        Element[] values;
        int setAll_value;
        int setAll_time;

        public Map(int size = 10)
        {
            globalTime = 0;
            values = new Element[size];
            setAll_value = 0;
            setAll_time = 0;
        }
        public void SetAll(int val)
        {
            globalTime++;
            setAll_value = val;
            setAll_time = globalTime;
        }
        public int Get(int key)
        {
            if (values[key].time < setAll_time)
                return setAll_value;
            else
                return values[key].value;
        }
    }
}
