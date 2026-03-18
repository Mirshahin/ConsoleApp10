


using ConsoleApp10;

public class Program
{ static void Main(string[] args)
    {
        #region
        //User Base = new User();


        //    Base.Name = "Edalet";




        //Base.Email = "edalet1234@gmail.com";
        //Console.WriteLine("İstifadəçinin adı: " + Base.Name);
        //Console.WriteLine("İstifadəçinin emaili: " + Base.Email);
        #endregion

        #region
        //Admin customer = new Admin();
        //customer.Role="Admin";
        // customer.Balance = 1000m; 
        //Console.WriteLine("Musteri selahiyyeti: "+ customer.Role);
        //Console.WriteLine("Musterinin balansi: " + customer.Balance);
        #endregion

        #region
        //Product product = new Product();


        //product.Name = "Laptop";
        //product.Price = 1500m;
        //product.Stock = 10;


        //Console.WriteLine($"Mehsulun adi: {product.Name}\n Qiymeti: {product.Price}\n Sayi: {product.Stock}");
        //#endregion
        #endregion


        #region
        //try
        //{
        //    // Phone obyekti yaradırıq
        //    Phone myPhone = new Phone("iPhone 15", 2500m, 10, "Apple", 256);
        //    Console.WriteLine($"Telefon: {myPhone.Brand} {myPhone.Name}, Yaddaş: {myPhone.Storage}GB, Qiymət: {myPhone.Price} AZN, Stok: {myPhone.Stock}");

        //    // Laptop obyekti yaradırıq
        //    Laptop myLaptop = new Laptop("ThinkPad", 3200m, 5, 16, "Intel Core i7");
        //    Console.WriteLine($"Noutbuk: {myLaptop.Name}, RAM: {myLaptop.RAM}GB, Prosessor: {myLaptop.Processor}, Qiymət: {myLaptop.Price} AZN, Stok: {myLaptop.Stock}");


        //}
        //catch (ArgumentException ex)
        //{
        //    Console.WriteLine("Xəta: " + ex.Message);
        #endregion

        istifadechi customer1 = new istifadechi { Name = "Ədalət", Email = "edalet@gmail.com" };

      
        Product laptop = new Product { Name = "MacBook Pro", Price = 3000m, Stock = 5 };

        Console.WriteLine($"Sifarişdən əvvəl {laptop.Name} stoku: {laptop.Stock}");
        Console.WriteLine(new string('-', 30));
        {
        
            Order firstOrder = new Order(customer1, laptop, 2);

            Console.WriteLine("Sifariş uğurla tamamlandı!");
            Console.WriteLine($"Müştəri: {firstOrder.Customer.Name}");
            Console.WriteLine($"Məhsul: {firstOrder.Product.Name}");
            Console.WriteLine($"Say: {firstOrder.Quantity}");
            Console.WriteLine($"Ödəniləcək məbləğ (TotalPrice): {firstOrder.TotalPrice} AZN");

            Console.WriteLine(new string('-', 30));
            Console.WriteLine($"Sifarişdən sonra qalan {laptop.Name} stoku: {laptop.Stock}");

            Console.WriteLine(new string('-', 30));

           
            Console.WriteLine("İkinci sifariş cəhdi (4 ədəd istəyirik)...");
            Order secondOrder = new Order(customer1, laptop, 4); 
        }

    }
}