using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Dto
{
    public record MessageDto(Guid Receiver, string Message, DateTime SendedAt);
}
