using Glitch.Functional.Parsing.Results;

namespace Glitch.Functional.Parsing;

public interface IParseResult<TToken, out T> : IResult<T, ParseError>
{
    ITokenSequence<TToken> Remaining { get; init; }

    virtual T Unwrap() => Match(FN.Identity, err => err.Throw<T>());
    virtual ParseError UnwrapError() => Match(_ => throw new InvalidCastException("ParseResult was not an error"), FN.Identity);
}
