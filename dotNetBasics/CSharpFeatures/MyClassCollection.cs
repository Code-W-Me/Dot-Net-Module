using System.Collections;

namespace CSharpFeatures
{
    public class MyClassCollection  : IEnumerable
    {
        private List<string> days = new List<string>() {"Mon", "Tue", "Wed" };
        public void Add(string str)
        {
            days.Add(str);
        }
        public IEnumerator GetEnumerator()
        {
            for(int i = 0; i < days.Count; i++)// use it for iterator
            {
                yield return days[i];
            }
        }
    }
}