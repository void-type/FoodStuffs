import type { IFailure } from '@/api/data-contracts';

// The shape of an application/problem+json response (RFC 9457) as written by ASP.NET Core.
export interface ProblemDetailsResponse {
  type?: string | null;
  title?: string | null;
  status?: number | null;
  detail?: string | null;
  traceId?: string | null;
  // Field path to messages. Only on validation problems, like a request that couldn't be bound.
  errors?: Record<string, string[]> | null;
}

const DEFAULT_SERVER_ERROR = 'The server encountered an error. Try again or contact the administrator.';

function isObject(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null && !(value instanceof Error);
}

export default class ProblemDetailsHelper {
  /** A domain failure response from HttpResponder: 400 with `{ items: [{ message, uiHandle }] }`. */
  static isFailureSet(error: unknown): error is { items?: IFailure[] | null } {
    return isObject(error) && Array.isArray(error.items);
  }

  /** A framework error response. An error with no JSON body (or a non-JSON one from a proxy) isn't one. */
  static isProblemDetails(error: unknown): error is ProblemDetailsResponse {
    return isObject(error)
      && !Array.isArray(error.items)
      && (typeof error.title === 'string' || isObject(error.errors));
  }

  /**
   * Convert a validation error key to the field name the inputs use (camelCase uiHandle).
   * `Name` becomes `name`, `$.id` becomes `id` and `GroceryItems[0].Quantity` becomes `groceryItems`.
   * Keys that aren't a property, like the empty key of a missing body, have no field.
   */
  static fieldNameFromPath(path: string): string | null {
    const first = path.replace(/^\$\.?/, '').split('.')[0].replace(/\[\d*\]/g, '');

    if (!first) {
      return null;
    }

    return first.charAt(0).toLowerCase() + first.slice(1);
  }

  /** One failure per message of a validation problem. A problem without `errors` becomes a single failure of the title. */
  static toFailures(problem: ProblemDetailsResponse): IFailure[] {
    const failures: IFailure[] = [];

    Object.entries(problem.errors ?? {}).forEach(([path, messages]) => {
      const uiHandle = ProblemDetailsHelper.fieldNameFromPath(path);
      (messages ?? []).forEach(message => failures.push({ message, uiHandle }));
    });

    if (failures.length === 0) {
      failures.push({ message: problem.title || 'The request was not valid.', uiHandle: null });
    }

    return failures;
  }

  /** The text for an unhandled server error, with the trace ID so the user can report it. */
  static toServerErrorMessage(error: unknown): string {
    if (!ProblemDetailsHelper.isProblemDetails(error)) {
      return DEFAULT_SERVER_ERROR;
    }

    const title = error.title || DEFAULT_SERVER_ERROR;

    if (!error.traceId) {
      return title;
    }

    return `${title} Reference: ${error.traceId}`;
  }
}
