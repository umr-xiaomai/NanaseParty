using System;
namespace ScenesScripts.Lobby.Pet
{
    public class UserPetInfo
    {
        public string PetName { set; get; } = string.Empty;
        public string PetSelect { set; get; } = string.Empty;

        /// <summary>
        /// 领养日期 
        /// </summary>
        public DateTime Date_Select { set; get; } = DateTime.MinValue;



    }
}
