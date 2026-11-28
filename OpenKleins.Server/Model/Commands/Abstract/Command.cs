namespace OpenKleins.Server.Model.Commands.Abstract
{
    public abstract class Command
    {
        public abstract string Name { get; }

        public virtual string? Description { get; }

        public virtual string[] Aliases => [];

        public abstract void Execute(string[] args);
    }
}





