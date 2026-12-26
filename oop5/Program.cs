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

            #region Q3
            /* a) A static field belongs to the class and is shared by all objects; an instance
                  field belongs to each object separately.
               b) A static method belongs to the class and is called with the class name. It can not
                  directly access instance members (there is no object), only static ones.
               c) A static constructor initializes static members. It has no access modifier or
                  parameters and runs automatically once, before the first use of the class.
               d) A static class contains only static members. No, you can not create an object
                  from it and it can not be inherited. */
            #endregion

            #region Q4
            /* a) A method that is written as if it belonged to an existing type, without changing
                  or inheriting that type.
               b) The this keyword.
               c) Inside a non-generic, non-nested static class.
               d) No, it can only access the public (and internal) members. */
            #endregion

            #region Q5
            /* a) A class whose definition is split over several files using the partial keyword.
               b) To organize big classes by responsibility, and so several developers can work
                  on different parts without conflicts (or to separate generated code).
               c) A method declared in one part and (optionally) implemented in another part.
               d) The declaration and all calls to it are removed by the compiler, with no error. */
            #endregion


            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine();

            #region Static constructor
            // First use of a static member: the static constructor runs automatically
            Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());
            Console.WriteLine();
            #endregion

            #region Creating shipments (static field)
            DeliveryUtilities.PrintSectionTitle("Creating Shipments...");
            Console.WriteLine();

            StandardShipment standardShipment = new StandardShipment(
                "SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment expressShipment = new ExpressShipment(
                "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Alexandria", "Corniche Street", 7), 30);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment internationalShipment = new InternationalShipment(
                "SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Main Street", 22),
                "Germany", 100);
            Console.WriteLine("International Shipment Created");

            Console.WriteLine();
            Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());
            Console.WriteLine();
            #endregion

            #region Object copying (reference assignment)
            DeliveryUtilities.PrintSectionTitle("Object Copying");
            Console.WriteLine();

            Shipment firstShipment = standardShipment;
            Shipment assignedShipment = firstShipment;   
            Console.WriteLine("Original Shipment  : " + firstShipment.TrackingCode);
            Console.WriteLine("Assigned Shipment  : " + assignedShipment.TrackingCode);
            Console.WriteLine();
            Console.WriteLine("Same Object : " + ReferenceEquals(firstShipment, assignedShipment));

            Shipment copiedShipment = firstShipment.CopyShipment();   
            Console.WriteLine("Same Object (CopyShipment) : " + ReferenceEquals(firstShipment, copiedShipment));
            Console.WriteLine();
            #endregion

            #region Shallow copy
            DeliveryUtilities.PrintSectionTitle("Shallow Copy", '-');
            Console.WriteLine();

            Shipment shallowCopy = standardShipment.ShallowCopy();
            Console.WriteLine("Original Shipment Address : " + standardShipment.Destination.City);
            Console.WriteLine("Copied Shipment Address   : " + shallowCopy.Destination.City);
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine("Original Shipment Address : " + standardShipment.Destination.City);
            Console.WriteLine("Copied Shipment Address   : " + shallowCopy.Destination.City);
            Console.WriteLine();
            Console.WriteLine("Same Shipment Object        : " + ReferenceEquals(standardShipment, shallowCopy));
            Console.WriteLine("Same DeliveryAddress Object : "
                              + ReferenceEquals(standardShipment.Destination, shallowCopy.Destination));
            Console.WriteLine();
            #endregion

            #region Deep copy
            DeliveryUtilities.PrintSectionTitle("Deep Copy", '-');
            Console.WriteLine();

            standardShipment.Destination.City = "Cairo";   // restore the original address
            Shipment deepCopy = standardShipment.DeepCopy();
            Console.WriteLine("Original Shipment Address : " + standardShipment.Destination.City);
            Console.WriteLine("Copied Shipment Address   : " + deepCopy.Destination.City);
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            deepCopy.Destination.City = "Giza";
            Console.WriteLine();
            Console.WriteLine("Original Shipment Address : " + standardShipment.Destination.City);
            Console.WriteLine("Copied Shipment Address   : " + deepCopy.Destination.City);
            Console.WriteLine();
            Console.WriteLine("Same DeliveryAddress Object : "
                              + ReferenceEquals(standardShipment.Destination, deepCopy.Destination));
            Console.WriteLine();
            #endregion

            #region Tracking status (partial method is called on every update)
            DeliveryUtilities.PrintSectionTitle("Tracking Status");
            Console.WriteLine();
            standardShipment.UpdateTrackingStatus("In Transit");
            expressShipment.UpdateTrackingStatus("Out For Delivery");
            internationalShipment.UpdateTrackingStatus("Delivered");
            Console.WriteLine();
            #endregion

            #region Extension methods
            DeliveryUtilities.PrintSectionTitle("Extension Methods");
            Console.WriteLine();
            Console.WriteLine(standardShipment.GetSummary());
            Console.WriteLine(expressShipment.GetSummary());
            Console.WriteLine(internationalShipment.GetSummary());
            Console.WriteLine();
            Console.WriteLine(standardShipment.TrackingCode + " Is Delivered : " + standardShipment.IsDelivered());
            Console.WriteLine(internationalShipment.TrackingCode + " Is Delivered : " + internationalShipment.IsDelivered());
            Console.WriteLine();
            #endregion

            #region Static utilities and static method
            DeliveryUtilities.PrintSectionTitle("Static Utilities");
            Console.WriteLine();
            DeliveryUtilities.PrintSectionTitle("Delivery Center", '-');
            Console.WriteLine();
            Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());
            Console.WriteLine();
            #endregion

            #region Partial method
            DeliveryUtilities.PrintSectionTitle("Partial Method");
            Console.WriteLine();
            standardShipment.UpdateTrackingStatus("Delivered");
            Console.WriteLine();
            #endregion

            #region Assignment 04 functionality still works
            DeliveryUtilities.PrintSectionTitle("Assignment 04 Features");
            Console.WriteLine();

            DeliveryCenter deliveryCenter = new DeliveryCenter();
            deliveryCenter.CenterName = "Cairo Center";
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);

            deliveryCenter.PrintAllShipments();

            deliveryCenter.PrintTrackingStatuses();
            Console.WriteLine();

            DeliveryReport.PrintInsurance(standardShipment);
            DeliveryReport.PrintInsurance(expressShipment);
            DeliveryReport.PrintInsurance(internationalShipment);
            Console.WriteLine();

            // CompletedShipment now implements ITrackable and IInsurable
            CompletedShipment completedShipment = new CompletedShipment(
                "SH100", "Books", 2, 40, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            DeliveryReport.PrintShipment(completedShipment);
            DeliveryReport.PrintInsurance(completedShipment);
            Console.WriteLine();
            #endregion

            DeliveryUtilities.PrintSectionTitle("Assignment Completed");

        }
    }
}
