using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace CMS_Admin.BAL.Services.RAG
{
    public interface IDocumentChunker
    {
        List<string> ChunkText(string text, int chunkSize = 1000, int chunkOverlap = 200);
    }

    public class DocumentChunker : IDocumentChunker
    {
        public List<string> ChunkText(string text, int chunkSize = 1000, int chunkOverlap = 200)
        {
            var chunks = new List<string>();

            if (string.IsNullOrWhiteSpace(text))
            {
                return chunks;
            }

            // Clean & normalize whitespace / line breaks
            var normalizedText = text.Replace("\r\n", "\n").Replace("\r", "\n").Trim();

            // Safety guards for chunkSize and chunkOverlap
            if (chunkSize <= 0) chunkSize = 1000;
            if (chunkOverlap < 0) chunkOverlap = 0;
            if (chunkOverlap >= chunkSize) chunkOverlap = chunkSize / 5;

            // If text is shorter than or equal to chunkSize, return as single chunk
            if (normalizedText.Length <= chunkSize)
            {
                chunks.Add(normalizedText);
                return chunks;
            }

            int textLength = normalizedText.Length;
            int currentIndex = 0;

            while (currentIndex < textLength)
            {
                int remainingLength = textLength - currentIndex;

                // If remaining characters fit in one chunk
                if (remainingLength <= chunkSize)
                {
                    var lastChunk = normalizedText.Substring(currentIndex).Trim();
                    if (!string.IsNullOrWhiteSpace(lastChunk))
                    {
                        chunks.Add(lastChunk);
                    }
                    break;
                }

                // Window end candidate
                int potentialEnd = currentIndex + chunkSize;

                // Look for natural boundary (paragraph, sentence, or word boundary) near potentialEnd
                int breakPoint = FindBestBreakPoint(normalizedText, currentIndex, potentialEnd);

                var chunk = normalizedText.Substring(currentIndex, breakPoint - currentIndex).Trim();
                if (!string.IsNullOrWhiteSpace(chunk))
                {
                    chunks.Add(chunk);
                }

                // Compute next start index with overlap
                int nextIndex = breakPoint - chunkOverlap;

                // Advance forward to the start of the next word if we landed in the middle of a word
                if (nextIndex < breakPoint && nextIndex > currentIndex)
                {
                    while (nextIndex < breakPoint && !char.IsWhiteSpace(normalizedText[nextIndex]))
                    {
                        nextIndex++;
                    }
                    // Skip any leading whitespace
                    while (nextIndex < breakPoint && char.IsWhiteSpace(normalizedText[nextIndex]))
                    {
                        nextIndex++;
                    }
                }

                // Guard against infinite loop
                if (nextIndex <= currentIndex)
                {
                    nextIndex = breakPoint;
                }

                currentIndex = nextIndex;
            }

            return chunks;
        }

        private static int FindBestBreakPoint(string text, int start, int maxEnd)
        {
            if (maxEnd >= text.Length)
            {
                return text.Length;
            }

            // Search backwards from maxEnd up to 25% of chunk window for natural boundaries
            int windowSize = maxEnd - start;
            int searchLimit = Math.Max(start + (int)(windowSize * 0.75), start + 1);

            // 1. Try paragraph break (\n\n)
            for (int i = maxEnd; i >= searchLimit; i--)
            {
                if (i < text.Length && text[i] == '\n' && i > start && text[i - 1] == '\n')
                {
                    return i + 1;
                }
            }

            // 2. Try sentence endings (. ! ?) followed by space or newline
            for (int i = maxEnd; i >= searchLimit; i--)
            {
                if (i < text.Length && (text[i] == '.' || text[i] == '!' || text[i] == '?'))
                {
                    if (i + 1 < text.Length && (char.IsWhiteSpace(text[i + 1]) || text[i + 1] == '\n'))
                    {
                        return i + 1;
                    }
                }
            }

            // 3. Try word boundary (space or newline)
            for (int i = maxEnd; i >= searchLimit; i--)
            {
                if (i < text.Length && char.IsWhiteSpace(text[i]))
                {
                    return i;
                }
            }

            // Fallback: if no space found within the 25% search zone, cut at maxEnd
            return maxEnd;
        }
    }
}
