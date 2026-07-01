using product;

class a
{
    public static void Main(string[] args)
    {
      
        Console.WriteLine("do you want to add product /(true-false)");
        bool addproduct=Convert.ToBoolean(Console.ReadLine());
       List<products> myinvoice=new List<products>();

        while (addproduct==true)
        {
             Console.WriteLine("enter product name , price and quantity by order ");
            products pr = new products(Console.ReadLine(), Convert.ToDouble(Console.ReadLine()), Convert.ToInt32(Console.ReadLine()));
            myinvoice.Add(pr);
            Console.WriteLine("do you want to add product /(true-false)");
            addproduct=Convert.ToBoolean(Console.ReadLine());

        }
        double subtotal = 0;
            foreach(products p in myinvoice)
        {
            double itemtotal = p.price * p.quantity;
            Console.WriteLine(" item name : " + p.name + " item price " + p.price + " item quantity " + p.quantity + "  full price=" + itemtotal);
             subtotal = subtotal + itemtotal;


        }
        double tax = subtotal * 0.16;
        double total = subtotal + tax;
        Console.WriteLine("__________________");
        Console.WriteLine("total: " + total);

    }
}