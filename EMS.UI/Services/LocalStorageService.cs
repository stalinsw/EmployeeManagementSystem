namespace EMS.UI.Services
{
    using Microsoft.JSInterop;

    public class LocalStorageService
    {
        private readonly IJSRuntime _js;

        public LocalStorageService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task SetToken(string token)
        {
            await _js.InvokeVoidAsync("localStorage.setItem", "jwt", token);
        }

        public async Task<string> GetToken()
        {
            return await _js.InvokeAsync<string>("localStorage.getItem", "jwt");
        }

        public async Task RemoveToken()
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", "jwt");
        }
    }
}
