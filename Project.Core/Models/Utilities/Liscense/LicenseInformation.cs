using System;
using System.Collections.Generic;

namespace Project.Core.Models.Utilities.Liscense
{
    enum GroupCompanyList
    {
        HuaThai,
        NCCBL,
        DRC,
        Demo,
        Epsilon,
    }

    public class LicenseInformation
    {
        private string _groupName;
        private List<KeyValuePair<string, string>> _groupCompanies;
        private DateTime _licenseExpiryDate;
        private bool _isAccessEntireSolution;

        public LicenseInformation()
        {
            SetLicenseInformation(GroupCompanyList.NCCBL);
        }

        private void SetLicenseInformation(GroupCompanyList currentOrganization)
        {
            _groupCompanies = new List<KeyValuePair<string, string>>();

            if (currentOrganization == GroupCompanyList.HuaThai)
            {
                _groupName = "HuaThai";
                _groupCompanies.Add(new KeyValuePair<string, string>("0101", "HuaThai Tiles Limited."));
                _licenseExpiryDate = Convert.ToDateTime("31-Dec-2099");
                _isAccessEntireSolution = true;
            }

            else if (currentOrganization == GroupCompanyList.Epsilon)
            {
                _groupName = "Epsilon";

                _groupCompanies.Add(new KeyValuePair<string, string>("0101", "Epsilon Limited"));
                _licenseExpiryDate = Convert.ToDateTime("31-Dec-2099");
                _isAccessEntireSolution = false;
            }

            else if (currentOrganization == GroupCompanyList.NCCBL)
            {
                _groupName = "NCCBL";

                _groupCompanies.Add(new KeyValuePair<string, string>("0101", "NCC Bank Limited"));
                _licenseExpiryDate = Convert.ToDateTime("31-Dec-2099");
                _isAccessEntireSolution = false;
            }

            else if (currentOrganization == GroupCompanyList.DRC)
            {
                _groupName = "DRC";

                _groupCompanies.Add(new KeyValuePair<string, string>("0201", "Danish Refugee Council"));
                _licenseExpiryDate = Convert.ToDateTime("31-Dec-2099");
                _isAccessEntireSolution = false;
            }

        }

        public string GetGroupName()
        {
            return _groupName;
        }

        public List<KeyValuePair<string, string>> GetGroupCompanies()
        {
            return _groupCompanies;
        }

        public DateTime GetLicenseExpiryDate()
        {
            return _licenseExpiryDate;
        }
        public bool GetSolutionAccessLevel()
        {
            return _isAccessEntireSolution;
        }
    }
}
