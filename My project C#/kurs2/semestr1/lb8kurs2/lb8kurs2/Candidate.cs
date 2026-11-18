using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace lb8kurs2
{
    public class Candidate : INotifyPropertyChanged, IEditableObject
    {
        private struct CandidateData
        {
            internal string FullName;
            internal int BirthYear;
            internal string Language;
            internal string LevelLanguage;
            internal string Education;
            internal bool HasComputerSkills;
            internal int ExperienceYears;
            internal bool HasRecommendations;
        }

        private CandidateData _copyData;
        private CandidateData _currentData;

        public Candidate()
            : this("Новий кандидат", 2000, "Англійська", "B1", "Вища", false, 0, false)
        {
        }

        public Candidate(string fullName, int birthYear, string language, string levelLanguage,
                         string education, bool hasComputerSkills, int experienceYears, bool hasRecommendations)
        {
            FullName = fullName;
            BirthYear = birthYear;
            Language = language;
            LevelLanguage = levelLanguage;
            Education = education;
            HasComputerSkills = hasComputerSkills;
            ExperienceYears = experienceYears;
            HasRecommendations = hasRecommendations;
        }
        public string FullName
        {
            get { return _currentData.FullName; }
            set
            {
                if (_currentData.FullName != value)
                {
                    _currentData.FullName = value;
                    NotifyPropertyChanged(nameof(FullName));
                }
            }
        }
        public int BirthYear
        {
            get { return _currentData.BirthYear; }
            set
            {
                if (_currentData.BirthYear != value)
                {
                    _currentData.BirthYear = value;
                    NotifyPropertyChanged(nameof(BirthYear));
                }
            }
        }
        public string Education
        {
            get { return _currentData.Education; }
            set
            {
                if (_currentData.Education != value)
                {
                    _currentData.Education = value;
                    NotifyPropertyChanged(nameof(Education));
                }
            }
        }
        public bool HasComputerSkills
        {
            get { return _currentData.HasComputerSkills; }
            set
            {
                if (_currentData.HasComputerSkills != value)
                {
                    _currentData.HasComputerSkills = value;
                    NotifyPropertyChanged(nameof(HasComputerSkills));
                }
            }
        }

        public int ExperienceYears
        {
            get { return _currentData.ExperienceYears; }
            set
            {
                if (_currentData.ExperienceYears != value)
                {
                    _currentData.ExperienceYears = value;
                    NotifyPropertyChanged(nameof(ExperienceYears));
                }
            }
        }

        public bool HasRecommendations
        {
            get { return _currentData.HasRecommendations; }
            set
            {
                if (_currentData.HasRecommendations != value)
                {
                    _currentData.HasRecommendations = value;
                    NotifyPropertyChanged(nameof(HasRecommendations));
                }
            }
        }
        public string Language
        {
            get { return _currentData.Language; }
            set
            {
                if (_currentData.Language != value)
                {
                    _currentData.Language = value;
                    NotifyPropertyChanged(nameof(Language));
                }
            }
        }
        public string LevelLanguage
        {
            get { return _currentData.LevelLanguage; }
            set
            {
                if (_currentData.LevelLanguage != value)
                {
                    _currentData.LevelLanguage = value;
                    NotifyPropertyChanged(nameof(LevelLanguage));
                }
            }
        }
        public override string ToString() => $"{FullName} ({BirthYear} р.н., стаж: {ExperienceYears})";

        #region INotifyPropertyChanged Members
        public event PropertyChangedEventHandler? PropertyChanged;
        private void NotifyPropertyChanged(string info)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(info));
        }
        #endregion
        public void BeginEdit()
        {
            _copyData = _currentData;
        }
        public void CancelEdit()
        {
            _currentData = _copyData;
            NotifyPropertyChanged("");
        }
        public void EndEdit()
        {
            _copyData = new CandidateData();
        }

    }
}
