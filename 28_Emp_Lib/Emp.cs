using _27_CompanyAttr_Lib;

namespace _28_Emp_Lib
{

    [Serializable]
    [CompanyAttribute(CompanyName = "BVS")]
    public class Emp
    {
		private int _Id;

		private string _Name;

		private string _Address;

        [DeveloperAttribute(DeveloperName ="Sayli")]
        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

        [DeveloperAttribute(DeveloperName = "Shan")]
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        [DeveloperAttribute(DeveloperName = "Kruu")]
        public string Address
		{
			get { return _Address; }
			set { _Address = value; }
		}



	}
}
