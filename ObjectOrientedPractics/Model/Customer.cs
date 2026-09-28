using ObjectOrientedPractics.Services;
using System;
using System.Collections.Generic;
using System.Text;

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
    private string _address;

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
            ValueValidator.AssertStringOnLength(value, 200, "FullName");

            _fullname = value;
        }
    }

    /// <summary>
    /// Возвращает и задаёт адрес покупателя.
    /// </summary>
    public string Address
    {
        get 
        {
            return _address;
        }
        set
        {
            ValueValidator.AssertStringOnLength(value, 500, "Address");

            _address = value;
        }
    }

    /// <summary>
    /// Создаёт экземпляр класса <see cref="Customer"/>.
    /// </summary>
    /// <param name="fullname">ФИО покупателя.</param>
    /// <param name="address">Адрес покупателя.</param>
    public Customer()
    {
        _id = IdGenerator.GetNextId();
    }

    public Customer(string fullname, string address)
    {
        FullName = fullname;
        Address = address;
        _id = IdGenerator.GetNextId();
    }
}


