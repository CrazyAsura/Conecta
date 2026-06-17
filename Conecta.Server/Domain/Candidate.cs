namespace Conecta.Server.Domain
{
    public class Candidate : User
    {
        public DateOnly BirthDate { get; private set; }
        public Ethnicity Etny { get; private set; }
        public Sex Sex { get; private set; }
        public Gender Gender { get; private set; }
        public Curriculum Curriculum { get; private set; }
        private Candidate(string name, string email, string passwordHash, DateOnly birthDate, Ethnicity etny, Sex sex, Gender gender)
            : base(name, email, passwordHash, true)
        {
            BirthDate = birthDate;
            Etny = etny;
            Sex = sex;
            Gender = gender;
        }

        public static Candidate Create(string name, string email, string passwordHash, DateOnly birthDate, Ethnicity etny, Sex sex, Gender gender)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be null or whitespace.", nameof(name));
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be null or whitespace.", nameof(email));
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash cannot be null or whitespace.", nameof(passwordHash));

            return new Candidate(name, email, passwordHash, birthDate, etny, sex, gender);
        }

        public static void Update(Candidate candidate, string name, string email, DateOnly birthDate, Ethnicity etny, Sex sex, Gender gender)
        {
            if (candidate == null)
                throw new ArgumentNullException(nameof(candidate), "Candidato não pode ser nulo.");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nome não pode ser nulo ou vazio.", nameof(name));
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email não pode ser nulo ou vazio.", nameof(email));
            if (string.IsNullOrWhiteSpace(birthDate.ToString()))
                throw new ArgumentException("Data de nascimento não pode ser nula ou vazia.", nameof(birthDate));
            if (etny == Ethnicity.UNKNOWN)
                throw new ArgumentException("Etnia não pode ser desconhecida.", nameof(etny));
            if (sex == Sex.UNKNOWN)
                throw new ArgumentException("Sexo não pode ser desconhecido.", nameof(sex));
            if (gender == Gender.UNKNOWN)
                throw new ArgumentException("Gênero não pode ser desconhecido.", nameof(gender));

            candidate.Name = name;
            candidate.Email = email;
            candidate.BirthDate = birthDate;
            candidate.Etny = etny;
            candidate.Sex = sex;
            candidate.Gender = gender;
        }
    }
}
