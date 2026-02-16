

namespace generics2.Services
{
    internal class CalculationServices
    {
        public T Max<T> (List<T> list) where T : IComparable 
            /*para poder comparar os elementos da lista, o tipo T deve implementar a interface IComparable*/
        {
           if (list.Count == 0)
            {
                throw new ArgumentException("The list can not be empty.");
            }



           T max = list[0];
            for (int i = 1; i < list.Count; i++)
            {
                if (list[i].CompareTo(max) > 0)
                {
                    max = list[i];
                }
            }
            return max;
        }
    }
}
