using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BlazingPizza.Pages
{
    public partial class Index
    {
        List<PizzaSpecial>? specials = new();
        Order order => OrderState.Order;

        protected override async Task OnInitializedAsync() =>
            specials = await HttpClient.GetFromJsonAsync<List<PizzaSpecial>>(
                $"{NavigationManager.BaseUri}specials");

        async Task RemovePizzaConfirmation(Pizza removePizza)
        {
            var messageParams = new
            {
                title = "Remove Pizza?",
                text = $"""Do you want to remove the "{removePizza.Special!.Name}" from your order?""",
                icon = "warning",
                buttons = new
                {
                    abort = new { text = "No, leave it in my order", value = false },
                    confirm = new { text = "Yes, remove pizza", value = true }
                },
                dangerMode = true
            };

            if (await JavaScript.InvokeAsync<bool>("swal", messageParams))
            {
                OrderState.RemoveConfiguredPizza(removePizza);
            }
        }
    }
}