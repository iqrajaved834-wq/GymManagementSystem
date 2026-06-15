using GymManagementSystem.DL;
using GymManagementSystem.Models;
using System.Data;

namespace GymManagementSystem.BL
{
    public class TrainerBL
    {
        public static DataTable GetAllTrainers()
        {
            return TrainerDL.GetAllTrainers();
        }

        public static DataRow GetTrainerById(int id)
        {
            return TrainerDL.GetTrainerById(id);
        }

        public static void AddTrainer(Trainer t)
        {
            TrainerDL.AddTrainer(t);
        }

        public static void UpdateTrainer(Trainer t)
        {
            TrainerDL.UpdateTrainer(t);
        }

        public static void DeleteTrainer(int id)
        {
            TrainerDL.DeleteTrainer(id);
        }
    }
}