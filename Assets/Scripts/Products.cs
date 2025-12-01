using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Products : MonoBehaviour
{
    [SerializeField] private Transform _content;
    [SerializeField] private ProductView _prefab;
    [SerializeField] private DescriptionView _descriptionView;

    private List<Product> _products = new List<Product>();

    private void Awake()
    {
        InitProduct();
        AddProductsToView();
    }
    private void InitProduct()
    {
        Product potate = new Product();
        potate.Name = "Картошка";
        potate.Description = "Свежий картофель, идеален для пожарки, варки и запекания";
        potate.Icon = Resources.Load<Sprite>("potate");
        potate.Price = 150;

        Product tomato = new Product();
        tomato.Name = "Помидор";
        tomato.Description = "Сочные и ароматные, подходят для салатов, соусов и свежих закусок.";
        tomato.Icon = Resources.Load<Sprite>("tomato");
        tomato.Price = 130;

        Product cucum = new Product();
        cucum.Name = "Огурец";
        cucum.Description = "Хрустящие и свежие, отлично дополнят салаты или станут легким nперекусом.";
        cucum.Icon = Resources.Load<Sprite>("cucum");
        cucum.Price = 160;

        Product salate = new Product();
        salate.Name = "Капуста";
        salate.Description = "Свежая белокочанная капуста –универсальный овощ для супов,салатов и тушения.";
        salate.Icon = Resources.Load<Sprite>("salate");
        salate.Price = 170;

        Product apple = new Product();
        apple.Name = "Яблоки";
        apple.Description = "Сладкие или кисло-сладкие,отличный перекус и ингредиент для десертов.";
        apple.Icon = Resources.Load<Sprite>("apple");
        apple.Price = 120;

        Product banana = new Product();
        banana.Name = "Бананы";
        banana.Description = "Спелые и сладкие, богаты калием – идеальный энергетический перекус.";
        banana.Icon = Resources.Load<Sprite>("banana");
        banana.Price = 120;

        Product lemon = new Product();
        lemon.Name = "Лимон";
        lemon.Description = "Ароматные цитрусы с кислинкой,подходят для чая, выпечки и соусов";
        lemon.Icon = Resources.Load<Sprite>("lemon");
        lemon.Price = 60;

        Product tea = new Product();
        tea.Name = "Чай";
        tea.Description = "Ароматный черный/зеленый чай – бодрящий напиток для любого времени дня.";
        tea.Icon = Resources.Load<Sprite>("tea");
        tea.Price = 300;

        _products.Add(potate);
        _products.Add(tomato);
        _products.Add(cucum);
        _products.Add(salate);
        _products.Add(apple);
        _products.Add(banana);
        _products.Add(lemon);
        _products.Add(tea);


    }

    private void AddProductsToView()
    {
        foreach (Product product in _products)
        {
            ProductView productView = Instantiate(_prefab, _content);
            productView.Set(product, _descriptionView);
        }

    }
}
