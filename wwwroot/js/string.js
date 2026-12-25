function isWhiteSpace(str) {
  var countWhiteSpace = 0;

  for (i = 0; i < str.length; i++) if (str[i] == " ") countWhiteSpace++;

  return countWhiteSpace == str.length;
}
