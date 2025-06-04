using ExpenseTrackerAPI.DTO;

namespace ExpenseTrackerAPI.IServices
{
    public interface IUserServices
    {
        IEnumerable<UserDTO> GetAll();
        UserDTO? GetById(Guid id);
        UserDTO? Create(UserCreateDTO userDTO);
        UserDTO? Update(UserUpdateDTO userDTO);
        void Delete(Guid id);
        IEnumerable<UserDTO> GetPaginated(int currentPage, int itemsPerPage);
        int GetTotalPages(int itemsPerPage);
    }
}
