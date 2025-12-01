using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Cart : MonoBehaviour
{
    [SerializeField] private Transform _content;
    [SerializeField] private ProductCartView _prefab;
    [SerializeField] private TMP_Text _count;
    [SerializeField] private Button _checkoutButton;
    [SerializeField] private Button _clearButton;

    private List<ProductInCart> _cartList = new List<ProductInCart>();

    private void Start()
    {

        _checkoutButton.onClick.AddListener(Checkout);
        _clearButton.onClick.AddListener(ClearCart);
    }

    public void AddProduct(Product product)
    {
        ProductInCart productInCart = FindProduct(product);

        if (productInCart == null)
        {
            productInCart = new ProductInCart();
            productInCart.Product = product;
            productInCart.Prefab = Instantiate(_prefab, _content);
            productInCart.Count = 1;

            productInCart.Prefab.AddButton.onClick.AddListener(() => AddProduct(product));
            productInCart.Prefab.RemoveButton.onClick.AddListener(() => RemoveProduct(product));

            _cartList.Add(productInCart);
        }
        else
        {
            productInCart.Count++;
        }

        productInCart.Prefab.UpdateInfo(product, productInCart.Count);
        UpdateCartUI();
    }

    public void RemoveProduct(Product product)
    {
        ProductInCart productInCart = FindProduct(product);

        if (productInCart != null)
        {
            productInCart.Count--;
            if (productInCart.Count == 0)
            {
                Destroy(productInCart.Prefab.gameObject);
                _cartList.Remove(productInCart);
            }
            else
            {
                productInCart.Prefab.UpdateInfo(product, productInCart.Count);
            }
        }

        UpdateCartUI();
    }

    public void ClearCart()
    {
        foreach (ProductInCart item in _cartList)
        {
            if (item.Prefab != null && item.Prefab.gameObject != null)
            {
                Destroy(item.Prefab.gameObject);
            }
        }

        _cartList.Clear();

 
        UpdateCartUI();


    }

    public void Checkout()
    {
        int totalCount = GetTotalProductCount();
        int totalSum = Sum();


        if (totalCount == 0)
        {
            Debug.Log("Корзина пуста. Добавьте товары перед оформлением заказа.");
            return;
        }

        Debug.Log($"Оформление заказа: {totalCount} товаров на сумму {totalSum} руб.");


        foreach (ProductInCart item in _cartList)
        {
            Debug.Log($"- {item.Product.Name}: {item.Count} шт. × {item.Product.Price} руб. = {item.Count * item.Product.Price} руб.");
        }

        Debug.Log($"Итого: {totalCount} товаров, {totalSum} руб.");


        ClearCart();

        Debug.Log("Заказ успешно оформлен! Корзина очищена.");
    }

    private void UpdateCartUI()
    {
        _count.text = $"Оформить ({Sum()})";
    }

    public int Sum()
    {
        int sum = 0;
        foreach (ProductInCart item in _cartList)
        {
            sum += item.Count * item.Product.Price;
        }
        return sum;
    }

    public int GetTotalProductCount()
    {
        int count = 0;
        foreach (ProductInCart item in _cartList)
        {
            count += item.Count;
        }
        return count;
    }

    public ProductInCart FindProduct(Product product)
    {
        foreach (ProductInCart item in _cartList)
        {
            if (item.Product == product)
            {
                return item;
            }
        }
        return null;
    }
}

[System.Serializable]
public class ProductInCart
{
    public Product Product;
    public ProductCartView Prefab;
    public int Count;
}