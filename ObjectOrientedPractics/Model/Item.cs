using ObjectOrientedPractics.Model.Enums;
using ObjectOrientedPractics.Services;
namespace ObjectOrientedPractics.Model;

/// <summary>
/// Хранит данные о товаре.
/// </summary>
public class Item
{
    /// <summary>
    /// Id товара.
    /// </summary>
    private readonly int _id;

    /// <summary>
    /// Название товара.
    /// </summary>
    private string _name;

    /// <summary>
    /// Описание товара.
    /// </summary>
    private string _info;

    /// <summary>
    /// Стоимость товара. 
    /// </summary>
    private double _cost;

    /// <summary>
    /// Возвращает Id товара.
    /// </summary>
    public int Id 
    {
        get
        { 
            return _id; 
        }
    }

    /// <summary>
    /// Возвращает и задаёт имя товара.
    /// </summary>
    public string Name
    {
        get
        {
            return _name;
        }
        set
        {
            ValueValidator.AssertStringOnLength(value, 200, "Name");

            _name = value;
        }
    }

    /// <summary>
    /// Возвращает и задаёт описание товара. Не более 1000 символов.
    /// </summary>
    public string Info
    {
        get 
        { 
            return _info; 
        }
        set
        {
            ValueValidator.AssertStringOnLength(value, 1000, "Info");

            _info = value;
        }
    }

    /// <summary>
    /// Возвращает и задаёт стоимость товара. От 0 до 100000.
    /// </summary>
    public double Cost
    {
        get
        { 
            return _cost; 
        }
        set 
        {
            ValueValidator.AssertOnRange(value, 0, 100000, "Cost");

            _cost = value;
        }
    }

    /// <summary>
    /// Возвращает и задаёт категорию товара.
    /// </summary>
    public Category Category { get; set; }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Item"/>.
    /// </summary>
    /// <param name="name">Название товара.</param>
    /// <param name="info">Описание товара.</param>
    /// <param name="cost">Стоимость товара.</param>
    /// <param name="categoty">Категория товара.</param>
    public Item(string name, string info, double cost, Category category)
    {
        Name = name;
        Info = info;
        Cost = cost;
        Category = category;
        _id = IdGenerator.GetNextId();
    }

}
