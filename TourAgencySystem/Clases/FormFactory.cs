using System.Windows.Forms;

namespace TourAgencySystem
{
    public static class FormFactory
    {
        public static Form CreateMainForm(UserRole role)
        {
            switch (role)
            {
                case UserRole.Admin:
                    return new AdminMainForm();
                case UserRole.Worker:
                    return new WorkerMainForm();
                case UserRole.Client:
                    return new ClientMainForm();
                default:
                    throw new System.NotImplementedException();
            }
        }

        public static void ShowEditUserForm(User user = null)
        {
            using (var form = new UserEditForm(user, new DataManager()))
            {
                form.ShowDialog();
            }
        }

        public static void ShowEditTourForm(Tour tour = null)
        {
            using (var form = new TourEditForm(tour, new DataManager()))
            {
                form.ShowDialog();
            }
        }

        public static void ShowReservationStatusForm(Reservation reservation)
        {
            using (var form = new ReservationStatusForm(reservation, new DataManager()))
            {
                form.ShowDialog();
            }
        }
    }
}