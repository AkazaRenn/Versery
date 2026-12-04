using Models.Server.Entities;

namespace Models.Server;

public class ServerErrorException(Error error): Exception(error.Error2) {
}
