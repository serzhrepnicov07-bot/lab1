using ObjectOrientedPractics.Model.Orders;
using ObjectOrientedPractics.Services;

namespace ObjectOrientedPractics.Model;

/// <summary>
/// Хранит данные о покупателе.
/// </summary>
public class Customer
{
    /// <summary>
    /// Уникальный ID покупателя.
    /// </summary>
    private readonly int _id;

    /// <summary>
    /// ФИО покупателя.
    /// </summary>
    private string _fullname;

    /// <summary>
    /// Адрес покупателя.
    /// </summary>
    private Address _address = new Address();

    /// <summary>
    /// Корзина покупателя.
    /// </summary>
    private Cart _cart;

    /// <summary>
    /// Cписок заказов покупателя.
    /// </summary>
    private List<Order> _orders;

    /// <summary>
    /// Возвращает корзину покупателя.
    /// </summary>
    public Cart Cart
    {
        get 
        { 
            return _cart; 
        }
        set 
        { 
            _cart = value; 
        }
    }

    /// <summary>
    /// Возвращает список заказов покупателя.
    /// </summary>
    public List<Order> Orders
    {
        get 
        { 
            return _orders; 
        }
        set 
        { 
            _orders = value; 
        }
    }

    /// <summary>
    /// Возвращает Id покупателя.
    /// </summary>
    public int Id
    {
        get 
        { 
            return _id; 
        }
    }

    /// <summary>
    /// Возвращает и задаёт ФИО покупателя.
    /// </summary>
    public string FullName
    {
        get 
        { 
            return _fullname; 
        }
        set
        {
            ValueValidator.AssertStringOnLength(value, 500, nameof(FullName));
            _fullname = value;
        }
    }

    /// <summary>
    /// Возвращает и задаёт адрес доставки покупателя.
    /// </summary>
    public Address Address
    {
        get 
        { 
            return _address; 
        }
        set 
        { 
            _address = value; 
        }
    }

    /// <summary>
    /// Список скидок покупателя.
    /// </summary>
    public List<IDiscount> Discounts { get; set; }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Customer"/>.
    /// </summary>
    /// <param name="fullname">ФИО покупателя.</param>
    /// <param name="address">Адрес доставки покупателя.</param>
    public Customer(string fullname, Address address)
    {
        _id = IdGenerator.GetNextId();
        FullName = fullname;
        Address = address;
        _cart = new Cart();
        _orders = new List<Order>();

        Discounts = new List<IDiscount>();
        Discounts.Add(new PointsDiscount());
    }

    /// <summary>
    /// Возвращает и задаёт, является ли покупатель приоритетным.
    /// </summary>
    public bool IsPriority { get; set; } = false;
}


