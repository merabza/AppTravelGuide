using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AppTravelGuide.Application.Repositories;

//ვიზიტების სურათების საქაღალდე, რომელიც CLI-სა და ვებ-აპს საერთო აქვთ (ბაზაში მხოლოდ ფაილის სახელია)
public interface IVisitImageStorage
{
    //ფაილი ახალი, სერვერის შექმნილი სახელით ინახება (კლიენტის სახელი არასოდეს გამოიყენება) და ეს სახელი ბრუნდება
    Task<string> Save(int visitId, string extension, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);

    //ფაილის წასაკითხი ნაკადი; null, თუ ასეთი ფაილი საქაღალდეში არ არის
    Stream? OpenRead(string fileName);

    void Delete(string fileName);
}
