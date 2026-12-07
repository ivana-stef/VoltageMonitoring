interface ProblemDetails {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

export async function errorMessage(response: Response, what: string): Promise<string> {
  try {
    const problem = (await response.json()) as ProblemDetails
    const reasons = problem.errors ? [...new Set(Object.values(problem.errors).flat())] : []

    if (reasons.length > 0) return `${what}: ${reasons.join(' ')}`
    if (problem.detail ?? problem.title) return `${what}: ${problem.detail ?? problem.title}`
  } catch {
  }
  return `${what} (${response.status} ${response.statusText})`
}
