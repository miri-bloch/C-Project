using System;
using System.Collections.Generic;
using System.Text;

namespace DalFacade.DO
{
    public record StudentQuestion
    (
        int StudentQuestionId,
        int studentId,
        int testId,
        int questionId,
        int examineeAnswerId
    )
    {
    public StudentQuestion() : this(0, 0, 0, 0, 0) { }
}}
