namespace oop5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /* a) Assigning one object variable to another copies only the reference, so both
                  variables point to the same object.
               b) No. No new object is created; there is still one object with two names.
               c) Copying an object creates a new, separate object with its own data.
                  Copying a reference just creates another variable pointing to the same object. */
            #endregion

            #region Q2
            /* a) Shallow copy: creates a new object and copies the field values as they are.
               b) Deep copy: creates a new object and also new copies of the objects it refers to.
               c) In a shallow copy the reference-type members are shared (same objects).
               d) In a deep copy the reference-type members are new, independent objects.
               e) When the copy will be modified independently (e.g. a shipment copy with its own
                  address), so changing the copy must not change the original. */
            #endregion

        }
    }
}
