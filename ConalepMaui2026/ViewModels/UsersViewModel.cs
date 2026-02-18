using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConalepMaui2026.Models;

using System.Collections.ObjectModel;
using ConalepMaui2026.Dtos;

namespace ConalepMaui2026.ViewModels
{
    public class UsersViewModel : BaseViewModel
    {
        private readonly UserService _userService;

        public ObservableCollection<UserDto> Users { get; } = new();

        public UsersViewModel(UserService userService)
        {
            _userService = userService;
        }

        public async Task LoadUsersAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                Users.Clear();

                var users = await _userService.GetUsersAsync();

                foreach (var user in users)
                    Users.Add(user);
            }
            finally
            {
                IsBusy = false;
            }
        }
        public async Task DeleteUserAsync(UserDto user)
        {
            if (IsBusy) return;

            if (user == null)
                return;

            try
            {
                IsBusy = true;

                await _userService.DeleteUserAsync(user.Id);

                // Remueve de la colección para actualizar la UI
                Users.Remove(user);
            }
            catch (Exception ex)
            {
                // Puedes manejar log o mostrar mensaje si quieres
                Console.WriteLine($"Error al eliminar: {ex.Message}");
                throw;
            }
            finally
            {
                IsBusy = false;
            }
        }

    }
}
