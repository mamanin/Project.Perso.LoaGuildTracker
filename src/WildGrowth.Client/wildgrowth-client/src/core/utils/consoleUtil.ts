const logSecret = (str: string | undefined, visibleChars = 4): string => {
  if (!str)
    return 'undefined';

  if (str.length <= visibleChars * 2)
    return '*'.repeat(str.length);

  return `${str.substring(0, visibleChars)}${'*'.repeat(str.length - visibleChars * 2)}${str.substring(str.length - visibleChars)}`;
};

export default {
  logSecret
};
